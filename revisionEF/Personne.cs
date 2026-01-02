using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace revisionEF
{
    public class Personne
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(200)]
        public string nom { get; set; }
        [Required, MaxLength(200)]
        public string prenom {  get; set; }
        [Required]
        public int age { get; set; }
    }
}
