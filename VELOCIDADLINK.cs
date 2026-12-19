using Orts.Simulation.Signalling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORTS.Scripting.Script
{
	/// <summary>
	/// Speed limit of the route through the junction linked to the signal item, shown while that route is set.
	/// The speed is given by the heads of the shape (head i, from 1 to 9, adds 5*2^(i-1) km/h). Each limit
	/// has its own aspect in sigcfg (SignalTypes_ETCS.inc), so that multiplayer clients, which do not run
	/// the script, take the limit from the aspect sent by the server: the highest limit not above the speed
	/// of the heads (30 km/h below it). STOP, with no limit: route not set, or no speed heads.
	/// </summary>
	public class VELOCIDADLINK : CsSignalScript
	{
		static readonly int[] Limites = { 30, 50, 60, 100, 120, 160, 220 };
		static readonly Aspect[] Aspectos = { Aspect.StopAndProceed, Aspect.Restricting, Aspect.Approach_1, Aspect.Approach_2, Aspect.Approach_3, Aspect.Clear_1, Aspect.Clear_2 };
		Aspect aspectoRuta = Aspect.Stop;

		public override void Initialize()
		{
			int velocidad = 0;
			int bit = 5;
			for (int i=1; i<10; i++)
			{
				if (HasHead(i)) velocidad += bit;
				bit *= 2;
			}
			if (velocidad > 0)
			{
				aspectoRuta = Aspectos[0];
				for (int i=1; i<Limites.Length; i++)
				{
					if (Limites[i] <= velocidad) aspectoRuta = Aspectos[i];
				}
			}
			SpeedLimitSetByScript = false;
		}

		public override void Update()
		{
			MstsSignalAspect = RouteSet ? aspectoRuta : Aspect.Stop;
			DrawState = DefaultDrawState(MstsSignalAspect);
		}
	}
}
