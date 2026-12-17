using CSharpFunctionalExtensions;

public class FunkoService(
    IFunkoRepository _repository,
    ISupplierService _supplierService,
    ICategoryService _categoryService,
    IStorageService _storageService,
    ILogger<FunkoService> _logger,
    ICache _cache
) : IFunkoService
{
    // =========================================================
    // CREATE
    // =========================================================
    // Invalidar caché en común
    private async Task InvalidarCacheFunkosAsync(long? id = null)
    {
        // Invalidar listado completo
        await _cache.RemoveAsync("FUNKO:ALL");

        // Invalidar Funko concreto, si se proporciona
        if (id.HasValue)
            await _cache.RemoveAsync($"FUNKO:{id.Value}");
    }
    /// <inheritdoc cref="IFunkoService.CreateFunkoAsync(FunkoCreateRequestDto, string, CancellationToken)"/>
    public async Task<Result<FunkoDto, DomainError>> CreateFunkoAsync(
        FunkoCreateRequestDto funko,
        string email = "admin@email.com",
        CancellationToken ct = default)
    {
        _logger.LogDebug("[SERVICE-CREATE] Intentando crear un Funko.");
        // Comprobar si existe algún con ese username
        var exist = await _repository.ExistByNameAsync(funko.Name, 0, ct);
        if(exist)
            return Result.Failure<FunkoDto, DomainError>(
                ConflictError.Duplicate("Funko", funko.Name));
        // Obtener categoria y proveedor
        var rs = _supplierService.GetSupplierByIdAsync(funko.SupplierId, ct);
        var rc = _categoryService.GetCategoryByIdAsync(funko.CategoryId, ct);
        await Task.WhenAll(rs, rc);
        var supplier = await rs;
        var category = await rc;
        // Comprobar el resultado de ambos
        if(supplier.IsFailure || category.IsFailure) // Si alguno de los dos es falla
            return supplier.IsFailure ? supplier.Error : category.Error; // se comprueba cual fue y se retorna el erro que ya es un result
        // Crear funko
        var response = await _repository.CreateFunkoAsync(
            funko.ToModel(), ct);
        // Invalidar caché 
        await InvalidarCacheFunkosAsync();
        // Retornar como dto
        response.Category = category.Value!.ToEntity();
        return Result.Success<FunkoDto, DomainError>(response.ToDto(supplier.Value))
            .Tap(f => _logger.LogInformation("[SERVICE-CREATE] Funko creado correctamente con ID {Id}.", f.Id));
    }

    // =========================================================
    // READ
    // =========================================================

    /// <inheritdoc cref="IFunkoService.GetFunkoByIdAsync(long, CancellationToken)"/>
    public async Task<Result<FunkoDto, DomainError>> GetFunkoByIdAsync(
        long id,
        CancellationToken ct)
    {
        string key = $"FUNKO:{id}";
        _logger.LogDebug(
            "[SERVICE-GET] Buscando Funko con ID {Id}.", id);
        // 1. Buscar en caché
        var cached = await _cache.GetTAsync<FunkoDto>(key);
        if (cached is not null)
            return Result.Success<FunkoDto, DomainError>(cached)
                .Tap(_ => _logger.LogInformation(
                    "[SERVICE-GET] Funko con ID {Id} recuperado desde caché.", id));
        // 2. Buscar en base de datos
        var response = await _repository.GetFunkoByIdAsync(id, ct);
        if (response is null)
            return Result.Failure<FunkoDto, DomainError>(
                FunkoError.NotFound(id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-GET] No se encontró el Funko con ID {Id}.", id));
        // 3. Obtener proveedor y convertir a DTO
        var toReturn = await _supplierService.GetSupplierByIdAsync(response.SupplierId)
            .Map(response.ToDto);
        // 4. Guardar en caché si la operación ha sido correcta
        if (toReturn.IsSuccess)
        {
            try
            {
                await _cache.SetAsync(key, toReturn.Value);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[SERVICE-GET] No se pudo guardar el Funko {Id} en caché.", id);
            }
        }
        return toReturn;
    }

    /// <inheritdoc cref="IFunkoService.GetAllFunkos(CancellationToken)"/>
    public async Task<Result<List<FunkoDto>, DomainError>> GetAllFunkos(
        CancellationToken ct = default)
    {
        const string key = "FUNKO:ALL";

        _logger.LogDebug(
            "[SERVICE-GETALL] Recuperando todos los Funkos.");
        // 1. Buscar en caché
        var cached = await _cache.GetTAsync<List<FunkoDto>>(key);
        if (cached is not null)
            return Result.Success<List<FunkoDto>, DomainError>(cached)
                .Tap(f => _logger.LogInformation("[SERVICE-GETALL] Se recuperaron {Count} Funkos desde caché.", f.Count));
        // 2. Obtener Funkos y proveedores
        var response = _repository.GetAllFunkosAsync(ct);
        var responseSuppliers = _supplierService.GetAllSuppliersAsync(ct);
        await Task.WhenAll(response, responseSuppliers);
        // 3. Crear diccionario de proveedores
        var dictionary = responseSuppliers.Result.Value
            .ToDictionary(s => s.Id);
        // 4. Convertir a DTO
        var toReturn = response.Result.AsParallel().Select(f =>
        {
            if (dictionary.TryGetValue(f.SupplierId, out var supplier))
                return f.ToDto(supplier);
            return f.ToDto(new Supplier());
        }).ToList();
        // 5. Guardar listado en caché
        try
        {
            await _cache.SetAsync(key, toReturn);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "[SERVICE-GETALL] No se pudo guardar el listado en caché.");
        }
        return Result.Success<List<FunkoDto>, DomainError>(toReturn)
            .Tap(_ => _logger.LogInformation(
                "[SERVICE-GETALL] Se recuperaron {Count} Funkos.",
                toReturn.Count));
    }


    /// <summary>
    /// Obtiene todos los Funkos, incluidos los eliminados,
    /// para la administración.
    /// </summary>
    public async Task<Result<List<FunkoDto>, DomainError>>
        GetAllFunkosForAdminAsync(
            CancellationToken ct = default)
    {
        _logger.LogDebug(
            "[SERVICE-GETALL-ADMIN] Recuperando todos los Funkos para administración.");

        // Obtener Funkos y proveedores simultáneamente.
        var funkosTask = _repository.GetAllFunkosForAdminAsync(ct);
        var suppliersTask = _supplierService.GetAllSuppliersAsync(ct);

        await Task.WhenAll(funkosTask, suppliersTask);

        var suppliersResult = await suppliersTask;

        if (suppliersResult.IsFailure)
        {
            return Result.Failure<List<FunkoDto>, DomainError>(
                suppliersResult.Error);
        }
        // Crear diccionario de proveedores.
        var dictionary = suppliersResult.Value.ToDictionary(s => s.Id);
        // Convertir los Funkos a DTO.
        var funkos = await funkosTask;
        var toReturn = funkos.Select(f =>
        {
            if (dictionary.TryGetValue(f.SupplierId, out var supplier))
                return f.ToDto(supplier);
            return f.ToDto(new Supplier());
        }).ToList();
        return Result.Success<List<FunkoDto>, DomainError>(toReturn)
            .Tap(f => _logger.LogInformation(
                "[SERVICE-GETALL-ADMIN] Se recuperaron {Count} Funkos para administración.",
                f.Count));
    }

    /// <inheritdoc cref="IFunkoService.GetPaginatedFunkos(int, int, CancellationToken)"/>
    public async Task<Result<PaginatedResouce<FunkoDto>, DomainError>> GetPaginatedFunkos(
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        // Llave para paginación
        string key = $"FUNKO:ALL-PAGINATED:{pageSize}";
        _logger.LogDebug(
            "[SERVICE-GETPAGINATED] Recuperando página {PageNumber} con tamaño {PageSize}.",
            pageNumber, pageSize);
        if(pageNumber == 1) // Si es la página 1, busca en caché
        {
            var cached = await _cache.GetTAsync<PaginatedResouce<FunkoDto>>(key);
            if(cached is not null) // si lo encuentra retorna directamente
                return Result.Success<PaginatedResouce<FunkoDto>, DomainError>(
                    cached)
                .Tap(_ => _logger.LogInformation(
                    "[SERVICE-GETPAGINATED] Se recuperaron {Count} Funkos de la página {PageNumber} desde el caché.",
                        cached.Count, pageNumber));
        }
        // Buscar en la base de datos
        var frepository = _repository.GetPaginatedFunkosAsync(
            pageNumber, pageSize, ct);
        var suppliers = _supplierService.GetAllSuppliersAsync(ct);
        await Task.WhenAll(frepository, suppliers);
        // Transformar la respuesta de los proveedores en un diccionario para mejorar busquedas
        var dictionary = suppliers.Result.Value.ToDictionary(s => s.Id); // a diccionario
        var response = await frepository; // obtener valor
        // Por cada funko asignar su proveedor y convertir a dto
        var toReturn = response.items.Select(f => {
            if(dictionary.TryGetValue(f.SupplierId, out var supplier))
            {
                return f.ToDto(supplier);
            }
            return f.ToDto(new Supplier());
        }).ToList();
        // Transpofmar la respuesta en un dto que representa mejor la paginación
        var paginatedResponse = new PaginatedResouce<FunkoDto>(
                toReturn,
                response.count,
                response.totalPages,
                response.HasPreviousPage,
                response.HasNextPage
            );
        // Guardar en caché solo si es la página 1 y contiene elementos
        if(response.count > 0 && pageNumber == 1)
            await _cache.SetAsync(key, paginatedResponse, TimeSpan.FromSeconds(60));
        return Result.Success<PaginatedResouce<FunkoDto>, DomainError>(
                paginatedResponse)
            .Tap(_ => _logger.LogInformation(
                "[SERVICE-GETPAGINATED] Se recuperaron {Count} Funkos de la página {PageNumber}.",
                response.items.Count, pageNumber));
    }

    // =========================================================
    // UPDATE
    // =========================================================

   /// <inheritdoc cref="IFunkoService.UpdateFunkoAsync(long, FunkoUpdateRequestDto, CancellationToken)"/>
    public async Task<Result<FunkoDto, DomainError>> UpdateFunkoAsync(
        long id,
        FunkoUpdateRequestDto request,
        CancellationToken ct = default)
    {
        _logger.LogDebug(
            "[SERVICE-UPDATE] Intentando actualizar el Funko con ID {Id}.",
            id);

        var existName = await _repository.ExistByNameAsync(request.Name, id, ct);
        if(existName)
            return Result.Failure<FunkoDto, DomainError>(
                ConflictError.Duplicate("Funko", request.Name))
                .Tap(_ => _logger.LogWarning("[SERVICE-UPDATE] Ya existe un funko con ese nombre."));

        // Actualizar en la base de datos principal 
        var response = await _repository.UpdateFunkoAsync(id, request, ct);
        if(response is null)
            return Result.Failure<FunkoDto, DomainError>(
                FunkoError.NotFound(id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATE] No se encontró el Funko con ID {Id}.",
                    id));
        var supplier = await _supplierService.GetSupplierByIdAsync(response.SupplierId); 
        
        // Invalidar caché 
        await InvalidarCacheFunkosAsync(id);
        // Retornar respuesta exitosa
        return Result.Success<FunkoDto, DomainError>(response.ToDto(supplier.Value))
                .Tap(f => _logger.LogInformation(
                    "[SERVICE-UPDATE] Funko con ID {Id} actualizado correctamente.",
                    f.Id));
    }
    /// <inheritdoc cref="IFunkoService.UpdatePriceAsync(long, FunkoUpdatePriceRequestDto, CancellationToken)"/>
    public async Task<Result<bool, DomainError>> UpdatePriceAsync(
        long Id,
        FunkoUpdatePriceRequestDto request,
        CancellationToken ct = default)
    {
        // Obtenemos el Funko actual antes de actualizar para conocer su precio previo
        var funkoActual = await _repository.GetFunkoByIdAsync(Id, ct);
        if(funkoActual is null)
            return Result.Failure<bool, DomainError>(
                FunkoError.NotFound(Id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATE] No se encontró el Funko con ID {Id}.",
                    Id));
        // Comprobar si el precio ha cambiando
        double precioAnterior = funkoActual.Price;
        bool haCambiadoElPrecio = precioAnterior != request.Price;
        // =====================================
        // Actualizar en la base de dATOS
        var response = await _repository.UpdatePriceFromFunkoAsync(Id, request, ct);
        // Invalidar caché 
        await InvalidarCacheFunkosAsync(Id);
        // Retornar respuesta exitosa
        return Result.Success<bool, DomainError>(response)
        .Tap(f => _logger.LogInformation(
            "[SERVICE-UPDATE] Funko con ID {Id} actualizado correctamente.",
            Id));
    }
    /// <inheritdoc cref="IFunkoService.UpdateCategoryFromAsync(long, FunkoUpdateCategoryRequestDto, CancellationToken)"/>
    public async Task<Result<FunkoDto, DomainError>> UpdateCategoryFromAsync(
        long id,
        FunkoUpdateCategoryRequestDto request,
        CancellationToken ct = default)
    {
        _logger.LogDebug(
            "[SERVICE-UPDATECATEGORY] Intentando actualizar la categoría del Funko con el ID {Id}.",
            id);
        // Actualizar la categoría en la db
        var response = await _repository.UpdateCategoryFromFunkoAsync(id, request, ct);
        
        if(response is null)
            return Result.Failure<FunkoDto, DomainError>(
                FunkoError.NotFound(id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATECATEGORY] No se encontró el Funko con ID {Id}.",
                    id));
        
        var supplier = await _supplierService.GetSupplierByIdAsync(response.SupplierId); // ejecutar si el anterior funciona
        // Invalidar caché 
        await InvalidarCacheFunkosAsync(id);
        return Result.Success<FunkoDto, DomainError>(response.ToDto(supplier.Value))
                .Tap(f => _logger.LogInformation(
                    "[SERVICE-UPDATECATEGORY] Funko con ID {Id} actualizado correctamente.",
                    f.Id));
    }
    /// <inheritdoc cref="IFunkoService.UpdateSupplierFromFunko(long, FunkoUpdateSupplierDto, CancellationToken)"/>
    public async Task<Result<FunkoDto, DomainError>> UpdateSupplierFromFunko(
        long id,
        FunkoUpdateSupplierDto request,
        CancellationToken ct = default)
    {
        _logger.LogDebug("[SERVICE-UPDATECATEGORY] Intentando actualizar la categoría del Funko con el ID {Id}.", id);
        var supplier = await _supplierService.GetSupplierByIdAsync(request.SupplierId, ct);
        // Verificar si existe el proveedor 
        if(supplier.IsFailure)
            return Result.Failure<FunkoDto, DomainError>(
                NotFoundError.FromResource("Supplier", request.SupplierId));
        // Actualizar en la base de datos
        var response = await _repository.UpdateSuplierFromFunkoAsync(id, request, ct);
        if(response is not null) // solo si lo encontró invalidar en caché
            // Invalidar caché 
            await InvalidarCacheFunkosAsync(id);
        return response is not null
            ? Result.Success<FunkoDto, DomainError>(response.ToDto(supplier.Value))
                .Tap(f => _logger.LogInformation(
                    "[SERVICE-UPDATESUPPLIER] Funko con ID {Id} actualizado correctamente.",
                    f.Id))
            : Result.Failure<FunkoDto, DomainError>(
                FunkoError.NotFound(id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATESUPPLIER] No se encontró el Funko con ID {Id}.",
                    id));
    }
    // =========================================================
    // DELETE / RESTORE
    // =========================================================

    /// <inheritdoc cref="IFunkoService.DeleteFunkoAsync(long, CancellationToken)"/>
    public async Task<Result<bool, DomainError>> DeleteFunkoAsync(
        long id,
        string email = "admin@correo.com",
        CancellationToken ct = default)
    {
        _logger.LogDebug("[SERVICE-DELETE] Intentando eliminar el Funko con ID {Id}.", id);
        // Comprobar y obtener el funko
        var exist = await _repository.GetFunkoByIdAsync(id, ct);

        if (exist is null)
            return Result.Failure<bool, DomainError>(
                FunkoError.NotFound(id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-DELETE] No se encontró el Funko con ID {Id}.",
                    id));
        // Eliminar en la base de datos
        var response = await _repository.DeleteFunkoAsync(id, ct);
        // Invalidar caché 
        await InvalidarCacheFunkosAsync(id);
        // Eliminar imagen en el storage service
        if (exist.Imagen is not null && exist.Imagen != "/uploads/funkos/default.png")
            await _storageService.DeleteFileAsync(exist.Imagen);
        // Retornar resultado satisfactorio
        return Result.Success<bool, DomainError>(response)
        .Tap(_ => _logger.LogInformation(
            "[SERVICE-DELETE] Funko con ID {Id} eliminado correctamente.",
            id));
    }

    /// <inheritdoc cref="IFunkoService.RestoreDeletedFunkoAsync(long, CancellationToken)"/>
    public async Task<Result<FunkoDto, DomainError>> RestoreDeletedFunkoAsync(
        long id,
        CancellationToken ct = default)
    {
        _logger.LogDebug("[SERVICE-RESTORE] Intentando restaurar el Funko con ID {Id}.", id);

        var response = await _repository.RestoreFunkoAsync(id, ct);
        if(response is null) 
            return Result.Failure<FunkoDto, DomainError>(
                FunkoError.NotFound(id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-Restore] No se encontró el Funko con ID {Id}.",
                    id));
        var supplier = await _supplierService.GetSupplierByIdAsync(response!.SupplierId, ct);
        // Invalidar caché 
        await InvalidarCacheFunkosAsync(id);
        return response is not null
            ? Result.Success<FunkoDto, DomainError>(response.ToDto(supplier.Value))
                .Tap(f => _logger.LogInformation(
                    "[SERVICE-RESTORE] Funko con ID {Id} restaurado correctamente.",
                    f.Id))
            : Result.Failure<FunkoDto, DomainError>(
                FunkoError.NotFound(id))
                .Tap(_ => _logger.LogWarning("[SERVICE-RESTORE] No se encontró un Funko eliminado con ID {Id}.", id));
    }

    // =========================================================
    // UPDATE IMAGE
    // =========================================================

    /// <inheritdoc cref="IFunkoService.UpdateFunkoAsync(long, FunkoUpdateRequestDto, CancellationToken)"/>
    public async Task<Result<FunkoDto, DomainError>> UpdateImageFromFunkoAsync(
        long id,
        IFormFile file,
        CancellationToken ct = default)
    {
        _logger.LogDebug("[SERVICE-UPDATE] Intentando actualizar la imagen del Funko con ID {Id}.", id);
        // Obtener funko desde el repositorio por su id
        var exist = await _repository.GetFunkoByIdAsync(id, ct); 
        if(exist is null)
            return Result.Failure<FunkoDto, DomainError>(
                FunkoError.NotFound(id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATE] No se encontró el Funko con ID {Id}.",
                    id));
        // Eliminar anterior en storage service
        var delete = await _storageService.DeleteFileAsync(exist.Imagen!);
        if(delete.IsFailure)
            return Result.Failure<FunkoDto, DomainError>(
                StorageError.ErrorEliminando())
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATE] No se pudo eliminar la imagen anterior del Funko con ID {Id}.", // TODO: proteger el resto de rutas
                    id));                                                                              // Crear usuario admin por defecto
        // Guardar nueva imagen en storage service                                                    // 
        var save = await _storageService.SaveFileAsync(file, "funkos");
        if(save.IsFailure)
            return Result.Failure<FunkoDto, DomainError>(
                StorageError.ErrorGuardando())
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATE] No se pudo guardar la nueva imagen del Funko con ID {Id}.",
                    id));
        // Actualizar en la base de datos
        var response = await _repository.UpdateImageFromFunkoAsync(id, save.Value, ct);
        if(!response)
            return Result.Failure<FunkoDto, DomainError>(
                StorageError.ErrorEliminando())
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATE] No se pudo agregar la nueva imagen del Funko con ID {Id}.",
                    id));
        exist.Imagen = save.Value; // actualizar la propiedad de la imagen en el objeto existente
        var supplier = await _supplierService.GetSupplierByIdAsync(exist.SupplierId); // ejecutar si el anterior 
        // Invalidar caché 
        await InvalidarCacheFunkosAsync(id);
        // retornar según si es nulo o no
        return Result.Success<FunkoDto, DomainError>(exist.ToDto(supplier.Value)) // se le pasa el proveedor para convertir
                .Tap(f => _logger.LogInformation(
                    "[SERVICE-UPDATE] Funko con ID {Id} actualizado correctamente.",
                    f.Id));
    }
    /// <inheritdoc cref="IFunkoService.UpdateFunkoCompleteAsync(long, FunkoUpdateCompleteRequestDto, CancellationToken)"/>
    public async Task<Result<FunkoDto, DomainError>> UpdateFunkoCompleteAsync(
        long id,
        FunkoUpdateCompleteRequestDto request,
        CancellationToken ct = default)
    {
        _logger.LogDebug("[SERVICE-UPDATE] Actualizando Funko {Id}.", id);
        // Comprobar nombre duplicado
        var existName = await _repository.ExistByNameAsync(request.Name, id, ct);

        if (existName)
            return Result.Failure<FunkoDto, DomainError>(
                ConflictError.Duplicate("Funko", request.Name)
            );
        // Comprobar proveedor
        var supplier = await _supplierService.GetSupplierByIdAsync(request.SupplierId, ct);

        if (supplier.IsFailure)
            return Result.Failure<FunkoDto, DomainError>(
                NotFoundError.FromResource("Supplier", request.SupplierId)
            );

        // Actualización completa en repositorio
        var response = await _repository.UpdateFunkoCompleteAsync(id, request, ct);

        if (response is null)
            return Result.Failure<FunkoDto, DomainError>(
                FunkoError.NotFound(id)
            );
        // Invalidar caché 
        await InvalidarCacheFunkosAsync(id);

        return Result.Success<FunkoDto, DomainError>(
            response.ToDto(supplier.Value)
        ).Tap(f => _logger.LogInformation(
            "[SERVICE-UPDATE] Funko {Id} actualizado correctamente.",
            f.Id
        ));
    }
    // LLamada para incrementar las visitas no usa row versión
    /// <inheritdoc cref="IFunkoService.IncrementarVisitasAsync(long, CancellationToken)"/>
    public async Task<Result<bool, DomainError>> IncrementarVisitasAsync(
        long id,
        CancellationToken ct = default)
    {
        Console.WriteLine("MODIFICANDP");
        await _repository.IncrementarVisitasAsync(id);
        Console.WriteLine("modificado");
        return Result.Success<bool, DomainError>(true);
    }
    /// <inheritdoc cref="IFunkoService.GetVisitasAsync(long, CancellationToken)"/>
    public async Task<Result<int, DomainError>> GetVisitasAsync(
        long id,
        CancellationToken ct = default)
    {
        int? visitas = await _repository.GetVisitas(id, ct);
        if (!visitas.HasValue) // o visitas is null
            return Result.Failure<int, DomainError>(
                FunkoError.NotFound(id)); 
        return Result.Success<int, DomainError>(visitas.Value);
    }
}
