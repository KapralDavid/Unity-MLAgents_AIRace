using UnityEngine;
using System.Collections;
using System;
using JetBrains.Annotations;

public class RearWheelDrive : MonoBehaviour
{
	private WheelCollider[] wheels;

	[SerializeField] private float speed;
	public float maxAngle = 30;
	public float maxTorque = 300;
	public GameObject wheelShape;

	// here we find all the WheelColliders down in the hierarchy
	public void Start()
	{
		wheels = GetComponentsInChildren<WheelCollider>();

		for (int i = 0; i < wheels.Length; ++i)
		{
			var wheel = wheels[i];

			// create wheel shapes only when needed
			if (wheelShape != null)
			{
				var ws = GameObject.Instantiate(wheelShape);
				ws.transform.parent = wheel.transform;
			}
		}
	}
	public void StopWheels()
	{
		foreach (WheelCollider wheel in wheels)
		{
			wheel.motorTorque = 0f;
			wheel.steerAngle = 0f;
		}
	}
	public void SetInput(float forwardAction, float turnAction)
	{
		speed = GetComponent<Rigidbody>().linearVelocity.magnitude;
		float angle = maxAngle * turnAction;
		float torque = maxTorque * forwardAction;

		foreach (WheelCollider wheel in wheels)
		{
			wheel.motorTorque = torque;
			if (wheel.transform.localPosition.z > 0)
			{
				wheel.steerAngle = angle;

			}


			// update visual wheels if any
			if (wheelShape)
			{
				Quaternion q;
				Vector3 p;
				wheel.GetWorldPose(out p, out q);

				// assume that the only child of the wheelcollider is the wheel shape
				Transform shapeTransform = wheel.transform.GetChild(0);
				shapeTransform.position = p;
				shapeTransform.rotation = q;
				shapeTransform.localScale = new Vector3(1, 1, 1);
			}

		}
	}

}
