using System.Collections.Generic;
using System.ComponentModel;

namespace AVD2.Models
{
    public class Departamento
    {
        public int DepartamentoID { get; set; }
        public string Nome { get; set; }

        [DisplayName("Instituição")]
        public int InstituicaoID { get; set; }

        
        public Instituicao? Instituicao { get; set; }

        
        public virtual ICollection<Curso>? Cursos { get; set; }
    }
}