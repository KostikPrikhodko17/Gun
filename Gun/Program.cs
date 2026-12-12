using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Gun
    {
        private bool isLoaded;

        private void Reload()
        {
            Console.WriteLine("Заряжаю...");

            isLoaded = true;

            Console.WriteLine("Заряженно!");
        }
        public void Shoot()
        {
            if (!isLoaded)
            {
                Console.WriteLine("Орудие не заряжено!");
                Reload();
            }
            Console.WriteLine("Бум-бум\n");
            isLoaded = false;
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Gun gun = new Gun();
            gun.Shoot();
        }
    }
}