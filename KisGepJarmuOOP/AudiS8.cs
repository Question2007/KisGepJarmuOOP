using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KisGepJarmuOOP
{
	internal class AudiS8 : Jarmu
	{
		private bool lezerblokkolo;
		public AudiS8(int aktualisSebesseg, string rendszam, bool lezerblokkolo) : base(aktualisSebesseg, rendszam)
		{
			this.lezerblokkolo = lezerblokkolo;
		}

		public bool Lezerblokkolo { get => lezerblokkolo; set => lezerblokkolo = value; }

		public override bool GyorshajtottE(int sebessegkorlat)
		{
			if (lezerblokkolo) { 
				return false;
			}
			if (this.aktualisSebesseg > sebessegkorlat)
			{
				return true;
			}
			else return false;
		}


		public override string ToString()
		{
			return $"Audi" + base.ToString() + " " + this.lezerblokkolo;
		}
	}
}
