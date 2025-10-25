using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_AISH.MVVM.ViewModels
{
    internal class GenteViewModels
    {
        public List<string> Gente { get; set; }
        public GenteViewModels()
        {
            Gente = new List<string>
            {
                "Juancho",
                "SalvaTrucha",
                "Mario",
                "Mariana",
                "Chon"

            };
        }
    }
}
