using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVM_AISH.MVVM.Models;

namespace MVVM_AISH.MVVM.ViewModels
{
    internal class PersonaViewModels
    {
        public Persona Persona { get; set; }

        public PersonaViewModels()
        {
            Persona = new Persona
            {
                Name = "Pepito",
                Age = 0,
                Married = true,
                Birthday = new DateTime(2002, 7, 2),
                Weight = 70,
                LunchTime = new TimeSpan(14, 0, 0)
            };

        }
    }
}
