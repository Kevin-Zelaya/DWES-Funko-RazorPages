using CSharpFunctionalExtensions;

public class SupplierService(
    ISupplierRepository _repository,
    IFunkoRepository _funkoRepository,
    ILogger<SupplierService> _logger,
    ICache _cache
) : ISupplierService, IScoped
{
    // =========================================================
    // CREATE
    // =========================================================
    private async Task InvalidarCacheAsync(string? id = null)
    {
        if (id is not null)
        {
            try
            {
                await _cache.RemoveAsync($"SUPPLIER:{id}");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[SERVICE-CACHE] No se pudo invalidar la caché del proveedor {Id}.", id);
            }
        }
        try
        {
            await _cache.RemoveAsync("SUPPLIER:ALL");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[SERVICE-CACHE] No se pudo invalidar la caché general de proveedores.");
        }
    }
    /// <inheritdoc cref="ISupplierService.CreateSupplierAsync(SupplierCreateRequestDto, CancellationToken)"/>
    public async Task<Result<SupplierDto, DomainError>> CreateSupplierAsync(
        SupplierCreateRequestDto request,
        CancellationToken ct = default)
    {
        _logger.LogDebug(
            "[SERVICE-CREATESUPPLIER] Intentando crear un proveedor.");
        // Comprobar si existe proveedor con ese nombre
        var exist = await _repository.ExistByNameAsync(request.Name, ct);
        if(exist)
            return Result.Failure<SupplierDto, DomainError>(
                ConflictError.Duplicate("Proveedor", request.Name));
        // Crear en repositorio
        var response = await _repository.CreateSupplierAsync(
            request, ct);
        await InvalidarCacheAsync();
        return Result.Success<SupplierDto, DomainError>(response.ToDto())
            .Tap(s => _logger.LogInformation(
                "[SERVICE-CREATESUPPLIER] Proveedor creado correctamente con ID {Id}.",
                s.Id));
    }

    // =========================================================
    // READ
    // =========================================================

    /// <inheritdoc cref="ISupplierService.GetAllSuppliersAsync(CancellationToken)"/>
    public async Task<Result<List<SupplierDto>, DomainError>> GetAllSuppliersAsync(
        CancellationToken ct = default)
    {
        const string key = "SUPPLIER:ALL";
        _logger.LogDebug(
            "[SERVICE-GETSUPPLIERS] Recuperando todos los proveedores.");
        // Buscar en caché
        try
        {
            var cached = await _cache.GetTAsync<List<SupplierDto>>(key);

            if (cached is not null)
                return Result.Success<List<SupplierDto>, DomainError>(cached)
                    .Tap(s => _logger.LogInformation(
                        "[SERVICE-GETSUPPLIERS] Se recuperaron {Count} proveedores desde caché.",
                        s.Count));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[SERVICE-GETSUPPLIERS] Error al recuperar proveedores de caché.");
        }
        // Consultar repositorio
        var response = await _repository.GetAllSuppliersAsync(ct);
        var suppliers = response.Select(s => s.ToDto()).ToList();
        // Guardar en caché
        try
        {
            await _cache.SetAsync(key, suppliers);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "[SERVICE-GETSUPPLIERS] No se pudieron guardar los proveedores en caché.");
        }
        return Result.Success<List<SupplierDto>, DomainError>(suppliers)
            .Tap(s => _logger.LogInformation(
                "[SERVICE-GETSUPPLIERS] Se recuperaron {Count} proveedores.",
                s.Count));
    }

    /// <inheritdoc cref="ISupplierService.GetPaginatedSuppliersAsync(int, int, CancellationToken)"/>
    public async Task<Result<PaginatedResouce<SupplierDto>, DomainError>> GetPaginatedSuppliersAsync(
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        string key = $"SUPPLIER:ALL-PAGED:{pageSize}";

        _logger.LogDebug(
            "[SERVICE-GETPAGINATEDSUPPLIERS] Recuperando página {PageNumber} con tamaño {PageSize}.",
            pageNumber, pageSize);

        if (pageNumber == 1)
        {
            var cached = await _cache.GetTAsync<PaginatedResouce<SupplierDto>>(key);

            if (cached is not null)
                return Result.Success<PaginatedResouce<SupplierDto>, DomainError>(
                    cached);
        }

        var response = await _repository.GetPaginatedSuppliersAsync(
            pageNumber, pageSize, ct);

        var paginatedResponse = new PaginatedResouce<SupplierDto>(
            response.items.Select(s => s.ToDto()).ToList(),
            response.count,
            response.totalPages,
            response.HasPreviousPage,
            response.HasNextPage);

        if (response.count > 0 && pageNumber == 1)
            await _cache.SetAsync(key, paginatedResponse, TimeSpan.FromSeconds(60));

        return Result.Success<PaginatedResouce<SupplierDto>, DomainError>(
            paginatedResponse)
            .Tap(s => _logger.LogInformation(
                "[SERVICE-GETPAGINATEDSUPPLIERS] Se recuperaron {Count} proveedores de la página {PageNumber} de {TotalPages}.",
                s.Items.Count, pageNumber, s.TotalPages));
    }

    /// <inheritdoc cref="ISupplierService.GetSupplierByIdAsync(string, CancellationToken)"/>
    public async Task<Result<SupplierDto, DomainError>> GetSupplierByIdAsync(
        string id,
        CancellationToken ct = default)
    {
        string key = $"SUPPLIER:{id}";
        _logger.LogDebug(
            "[SERVICE-GETSUPPLIER] Buscando proveedor con ID {Id}.", id);
        // Buscar en caché
        try
        {
            var cached = await _cache.GetTAsync<SupplierDto>(key);

            if (cached is not null)
                return Result.Success<SupplierDto, DomainError>(cached)
                    .Tap(_ => _logger.LogInformation(
                        "[SERVICE-GETSUPPLIER] Proveedor con ID {Id} recuperado desde caché.",
                        id));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "[SERVICE-GETSUPPLIER] Error al recuperar proveedor de caché.");
        }
        // Buscar en repositorio
        var response = await _repository.GetSupplierByIdAsync(id, ct);

        if (response is null)
            return Result.Failure<SupplierDto, DomainError>(
                NotFoundError.FromResource("Supplier", id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-GETSUPPLIER] No se encontró el proveedor con ID {Id}.",
                    id));
        var toReturn = response.ToDto();
        // Guardar DTO en caché
        try
        {
            await _cache.SetAsync(key, toReturn);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "[SERVICE-GETSUPPLIER] No se pudo guardar el proveedor {Id} en caché.",
                id);
        }
        return Result.Success<SupplierDto, DomainError>(toReturn)
            .Tap(s => _logger.LogInformation("[SERVICE-GETSUPPLIER] Proveedor con ID {Id} recuperado correctamente.", s.Id));
    }

    // =========================================================
    // UPDATE
    // =========================================================

    /// <inheritdoc cref="ISupplierService.UpdateSupplierAsync(string, SupplierUpdateRequestDto, CancellationToken)"/>
    public async Task<Result<SupplierDto, DomainError>> UpdateSupplierAsync(
        string id,
        SupplierUpdateRequestDto request,
        CancellationToken ct = default)
    {
        string key = $"SUPPLIER:{id}";

        _logger.LogDebug(
            "[SERVICE-UPDATESUPPLIER] Intentando actualizar el proveedor con ID {Id}.",
            id);

        var response = await _repository.UpdateSupplierAsync(id, request, ct);
        if (response is not null) await InvalidarCacheAsync(id);
        return response is not null
            ? Result.Success<SupplierDto, DomainError>(response.ToDto())
                .Tap(s => _logger.LogInformation(
                    "[SERVICE-UPDATESUPPLIER] Proveedor con ID {Id} actualizado correctamente.",
                    s.Id))
            : Result.Failure<SupplierDto, DomainError>(
                NotFoundError.FromResource("Supplier", id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-UPDATESUPPLIER] No se encontró el proveedor con ID {Id}.",
                    id));
    }

    // =========================================================
    // DELETE
    // =========================================================

    /// <inheritdoc cref="ISupplierService.DeleteSupplierAsync(string, CancellationToken)"/>
    public async Task<Result<bool, DomainError>> DeleteSupplierAsync(
        string id,
        CancellationToken ct = default)
    {
        string key = $"SUPPLIER:{id}";

        _logger.LogDebug("[SERVICE-DELETESUPPLIER] Intentando eliminar el proveedor con ID {Id}.", id);
        // Comprobar si hay funkos
        var tiene = await _funkoRepository.ThereAreFunkosForSupplierAsync(id, ct);
        if (tiene) return Result.Failure<bool, DomainError>(SupplierError.HasFUnkos());
        var response = await _repository.DeleteSupplierAsync(id, ct);
        if (response) await InvalidarCacheAsync(id);
        return response
            ? Result.Success<bool, DomainError>(true)
                .Tap(_ => _logger.LogInformation(
                    "[SERVICE-DELETESUPPLIER] Proveedor con ID {Id} eliminado correctamente.",
                    id))
            : Result.Failure<bool, DomainError>(
                NotFoundError.FromResource("Supplier", id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-DELETESUPPLIER] No se encontró el proveedor con ID {Id}.",
                    id));
    }

    // =========================================================
    // RESTORE
    // =========================================================

    /// <inheritdoc cref="ISupplierService.RestoreSupplierAsync(string, CancellationToken)"/>
    public async Task<Result<bool, DomainError>> RestoreSupplierAsync(
        string id,
        CancellationToken ct = default)
    {
        _logger.LogDebug(
            "[SERVICE-RESTORESUPPLIER] Intentando restaurar el proveedor con ID {Id}.",
            id);

        var response = await _repository.RestoreSupplierAsync(id, ct);
        if (response) await InvalidarCacheAsync(id);
        return response
            ? Result.Success<bool, DomainError>(true)
                .Tap(_ => _logger.LogInformation(
                    "[SERVICE-RESTORESUPPLIER] Proveedor con ID {Id} restaurado correctamente.",
                    id))
            : Result.Failure<bool, DomainError>(
                NotFoundError.FromResource("Supplier", id))
                .Tap(_ => _logger.LogWarning(
                    "[SERVICE-RESTORESUPPLIER] No se encontró el proveedor eliminado con ID {Id}.",
                    id));
    }
}