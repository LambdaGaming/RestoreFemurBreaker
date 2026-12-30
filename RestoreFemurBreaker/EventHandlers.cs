using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items;
using LabApi.Events.Arguments.ObjectiveEvents;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Enums;
using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using MapGeneration;
using MEC;
using PlayerRoles;
using UnityEngine;
using static RestoreFemurBreaker.RestoreFemurBreaker;

namespace RestoreFemurBreaker;

public class EventHandlers : CustomEventsHandler
{
	private bool sacrificed = false;
	private int total = 0;

	private IEnumerator<float> Contain106()
	{
		AudioPlayer audio = AudioPlayer.CreateOrGet( "FemurBreakerAudio",
			onIntialCreation: (p) => p.AddSpeaker( "Main", isSpatial: false, maxDistance: 5000f ),
			condition: ( hub ) => hub.roleManager.CurrentRole.RoleTypeId == RoleTypeId.Scp106 || !hub.IsAlive() || hub.GetCurrentZone() == FacilityZone.HeavyContainment );
		audio.AddClip( "femur_breaker" );
		yield return Timing.WaitForSeconds( 20f );
		foreach ( var ply in Player.List )
		{
			if ( ply.Role == RoleTypeId.Scp106 )
				ply.Kill( "Recontainment", "SCP 1 0 6 CONTAINED SUCCESSFULLY" );
		}
	}

	public override void OnServerRoundStarted()
	{
		sacrificed = false;
		total = 0;
	}

	public override void OnPlayerDeath( PlayerDeathEventArgs ev )
	{
		if ( ev.Attacker == null && !ev.OldRole.IsScp() && !sacrificed )
		{
			Room rm = Room.Get( RoomName.Hcz106 ).First();
			float distance = Vector3.Distance( ev.OldPosition, rm.Position );
			if ( distance <= 25 )
			{
				sacrificed = true;
				if ( total >= Instance.Config.NumGenerators )
					rm.LightController?.OverrideLightsColor = Color.green;
				else
					rm.LightController?.OverrideLightsColor = Color.red;
			}
		}
	}

	public override void OnObjectiveActivatedGeneratorCompleted( GeneratorActivatedObjectiveEventArgs ev )
	{
		total++;
		if ( total >= Instance.Config.NumGenerators )
		{
			Room rm = Room.Get( RoomName.Hcz106 ).First();
			if ( sacrificed )
				rm.LightController?.OverrideLightsColor = Color.green;
			else
				rm.LightController?.OverrideLightsColor = Color.red;
		}
	}

	public override void OnPlayerInteractingDoor( PlayerInteractingDoorEventArgs ev )
	{
		if ( ev.Door.DoorName == DoorName.Hcz106Primiary || ev.Door.DoorName == DoorName.Hcz106Secondary )
		{
			bool validTarget = false;
			foreach ( Player ply in Player.List )
			{
				if ( ply.Role == RoleTypeId.Scp106 )
				{
					validTarget = true;
					break;
				}
			}
			if ( total >= Instance.Config.NumGenerators && sacrificed && validTarget && ev.Player.CurrentItem?.Type == ItemType.KeycardO5 )
			{
				Timing.RunCoroutine( Contain106() );
				Room rm = Room.Get( RoomName.Hcz106 ).First();
				rm.LightController?.OverrideLightsColor = Color.clear;
				ev.Door.Lock( DoorLockReason.NoPower, true );
				total = 0;
			}
		}
	}
}
