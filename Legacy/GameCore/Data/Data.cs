using Legacy.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Legacy
{
    public class Data
    {
        public readonly BestiaryManager Bestiary = new BestiaryManager();

        public void Save()
        {
            Bestiary.Save();
        }
    }
}
