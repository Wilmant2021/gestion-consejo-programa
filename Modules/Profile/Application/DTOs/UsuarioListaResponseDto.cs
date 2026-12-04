using System.Collections.Generic;

namespace Modules.Profile.Application.DTOs
{
public class UsuarioListaResponseDto
    {
        public int IdUsuario { get; set; }
        public string IdentityProviderId { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? SegundoNombre { get; set; }
        public string Apellido { get; set; } = string.Empty;
        public string? SegundoApellido { get; set; }
        public string CorreoInstitucional { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public List<RolProgramaResponseDto> RolesYProgramas { get; set; } = new();
        public List<ProgramaEstudianteResumenDto> ProgramasEstudiante { get; set; } = new();
    }

    public class ProgramaEstudianteResumenDto
    {
        public int IdEstudiantePrograma { get; set; }
        public int IdPrograma { get; set; }
        public string ProgramaNombre { get; set; } = string.Empty;
        public string CodigoEstudiantil { get; set; } = string.Empty;
        public int Semestre { get; set; }
        public string SituacionAcademica { get; set; } = string.Empty;
        public decimal PorcentajeCreditosAprobados { get; set; }
        public string PlanEstudio { get; set; } = string.Empty;
    }
}