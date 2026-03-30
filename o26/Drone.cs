using System;
using System.Collections.Generic;
using System.Text;

namespace o26
{
    internal class Drone : IFlyable, IShootable
    {
        public void Shoot()
        {
            Console.WriteLine("Drone shoots a bullet");
        }

        public void Fly()
        {
            Console.WriteLine("Drone flies up");
        }
    }
}
