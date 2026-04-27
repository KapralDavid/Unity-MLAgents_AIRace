using System.Collections.Generic;
using UnityEngine;

public class TrackCheckpoints : MonoBehaviour
{
    Vector3 checkpointForward;
    List<Checkpoint> checkpointList;
    void Awake()
    {
        Transform checkpointsTranform = transform.Find("Checkpoints");
        checkpointList = new List<Checkpoint>();
        foreach (Transform checkpointTransform in checkpointsTranform)
        {
            Checkpoint checkpoint = checkpointTransform.GetComponent<Checkpoint>();
            checkpoint.setTrackCheckpoints(this);
            checkpointList.Add(checkpoint);
        }
    }
    public void GetCheckpoint(Checkpoint checkpoint, CarAgent agent)
    {
        int checkpointIndex = checkpointList.IndexOf(checkpoint);
        if (checkpointIndex == agent.nextCheckpoint)
        {
            checkpointForward = checkpoint.transform.forward;
            agent.AddReward(+1f);
            if (checkpointIndex == checkpointList.Count - 1)
                agent.AddReward(+20f);
            agent.nextCheckpoint = (agent.nextCheckpoint + 1) % checkpointList.Count;
        }
        else
            agent.AddReward(-3f);
    }
    public Checkpoint NextCheckPointObject(int nextCheckpoint)
    {
        return checkpointList[nextCheckpoint];
    }
}
