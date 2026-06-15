using System.ComponentModel;

namespace AVD2.Models
{
    public class Curso
    {
        public int CursoID { get; set; }
        public string Nome { get; set; }

        [DisplayName("Carga Horária")]
        public int CargaHoraria { get; set; }

        [DisplayName("Departamento")]
        public int DepartamentoID { get; set; }
        public Departamento? Departamento { get; set; }
    }
}