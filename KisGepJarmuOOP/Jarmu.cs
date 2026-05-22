using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KisGepJarmuOOP
{
	internal abstract class Jarmu 
	{
		protected int aktualisSebesseg;
		private string rendszam;

		protected Jarmu(int aktualisSebesseg, string rendszam)
		{
			this.aktualisSebesseg = aktualisSebesseg;
			this.rendszam = rendszam;
		}

		public string Rendszam { get => rendszam; set => rendszam = value; }
		public int AktualisSebesseg { get => aktualisSebesseg; set => aktualisSebesseg = value; }

		public abstract bool GyorshajtottE(int sebessegkorlat);



		public override string ToString()
		{
			return $"{this.rendszam} - {this.aktualisSebesseg} km/h";
		}
	}
}
