using System.ComponentModel;

namespace RestoreFemurBreaker;

public class Config
{
	[Description( "Amount of generators that need to be fully activated in order to contain SCP-106." )]
	public int NumGenerators { get; set; } = 2;

	[Description( "Path to the femur_breaker.ogg file. Be sure to include the file name." )]
	public string SoundPath { get; set; } = "";
}
