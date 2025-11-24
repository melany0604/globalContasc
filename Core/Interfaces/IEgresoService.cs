using ContabilidadBackend.Core.DTOs;
using ContabilidadBackend.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ContabilidadBackend.Core.Interfaces
{
    public interface IEgresoService
    {
        Task<Egreso> CrearEgresoAsync(EgresoDTO dto);
        Task<List<Egreso>> ObtenerEgresosAsync();
        Task<bool> AutorizarEgresoAsync(long idEgreso, long idGerente);
    }
}
