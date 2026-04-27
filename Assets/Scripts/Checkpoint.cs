using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private TrackCheckpoints trackCheckpoints;
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CarAgent agent = other.GetComponentInParent<CarAgent>();
            if (agent != null)
                trackCheckpoints.GetCheckpoint(this, agent);
        }
    }
    public void setTrackCheckpoints(TrackCheckpoints trackCheckpoints)
    {
        this.trackCheckpoints = trackCheckpoints;
    }
}
