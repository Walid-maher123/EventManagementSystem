using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.CategoryDTOs
{
    public class CategoryDTO
    {
        [Required(ErrorMessage =" The Name of Category is Required ")]
        [StringLength(50,MinimumLength =3,ErrorMessage =" Length of Name Between 3 and 50")]
        public string Name { get; set; } = null!;
    }
}
