using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using UnityEngine;
using Unity.MLAgents.Actuators;

using Unity.MLAgents.SideChannels;
using Unity.VisualScripting;


public class CarAgent : Agent
{
    float dot;
    public RearWheelDrive car;
    TrackCheckpoints trackCheckpoints;
    public int nextCheckpoint;

    public override void Initialize()
    {
        trackCheckpoints = FindFirstObjectByType<TrackCheckpoints>();
    }
    private void StopCar()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        car.StopWheels();
    }
    public override void OnEpisodeBegin()
    {
        nextCheckpoint = 0;
        transform.position = new Vector3(-134, 2, -53) + new Vector3(Random.Range(-11f, +11f), 0, Random.Range(-5f, +5f));
        transform.forward = new Vector3(0, 0, -1);
        StopCar();
    }
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<float> continuousAction = actionsOut.ContinuousActions;
        continuousAction[0] = Input.GetAxis("Vertical");
        continuousAction[1] = Input.GetAxis("Horizontal");
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        //Agent controls the car
        Rigidbody rb = GetComponent<Rigidbody>();
        float forwardAction = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float turnAction = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);
        car.SetInput(forwardAction, turnAction);

        //Reward for moving forward
        float forwardSpeed = Mathf.Clamp(Vector3.Dot(transform.forward, rb.linearVelocity), 0f, 30f);
        AddReward(forwardSpeed * 0.0001f);
        Debug.Log(GetCumulativeReward());
    }
    public override void CollectObservations(VectorSensor sensor)
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        Vector3 checkpointForward = trackCheckpoints.NextCheckPointObject(nextCheckpoint).transform.forward;
        float directionDot = Vector3.Dot(checkpointForward, transform.forward);
        float distanceCheckpoint = Vector3.Distance(transform.position, trackCheckpoints.NextCheckPointObject(nextCheckpoint).transform.position);

        sensor.AddObservation(distanceCheckpoint);
        sensor.AddObservation(directionDot);
        sensor.AddObservation(rb.linearVelocity);
        sensor.AddObservation(rb.angularVelocity);

    }
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            AddReward(-2f);
            if (collision.relativeVelocity.magnitude > 20f)
            {
                AddReward(-20f);
                EndEpisode();
            }
        }
    }
    public void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            AddReward(-0.1f);
        }
    }

}
