using System;
using UnityEngine;

namespace MotorBehaviours
{
    public class MB_Pursue : LinearMotorBehaviour
    {
        [Header("Pursue Settings")]
        public GameObject target;
        public float maxPredictionTime = 3f;
        
        [Header("Debug Settings")]
        [Tooltip("If true, a red cross will appear at the predicted future position.")]
        public bool showGizmos = true;
        
        // --- State variables for Gizmo drawing ---
        private Vector3 futurePositionForGizmo;
        private bool shouldDrawGizmo = false;

        // the method that is called by the MotorManager
        public override Vector3? GetDesiredVelocity(MotorManager me)
        {
            // Reset gizmo state every frame
            shouldDrawGizmo = false;

            // Fail Fast: Check if target is missing
            if (target == null)
            {
                Debug.LogError($"[MotorBehaviours] Critical Error: Missing Target on {GetType().Name} component of GameObject '{gameObject.name}'.");
                Debug.Break();
                return Vector3.zero;
            }
            // Fail Fast: Check if target lacks a  MotorManager
            MotorManager targetManager = target.GetComponent<MotorManager>();
            if (targetManager == null)
            {
                Debug.LogError($"[MotorBehaviours] Critical Error: target '{target.name}' lacks a MotorManager in {GetType().Name} component of GameObject '{gameObject.name}'.");
                Debug.Break();
                return Vector3.zero;
            }

            // We use the out parameter to extract the calculated future position
            Vector3? desiredVelocity = MB_Pursue.GetDesiredVelocity(me, target, maxPredictionTime, out futurePositionForGizmo);
            
            // If the calculation was successful, authorize the Gizmo drawing
            if (desiredVelocity != null)
            {
                shouldDrawGizmo = true;
            }

            return desiredVelocity;
        }

        // Intermediate method. Retrives target's info
        // Modified to include an 'out' parameter to bubble up the future position
        public static Vector3? GetDesiredVelocity(MotorManager me, GameObject target, float maxPredictionTime, out Vector3 futurePosition)
        {
            futurePosition = Vector3.zero;

            // Fail Fast: Check if target is missing
            if (target == null)
            {
                Debug.LogError($"[MotorBehaviours] Critical Error: Missing Target in Pursue");
                Debug.Break();
                return Vector3.zero;
            }
            // Fail Fast: Check if target lacks a  MotorManager
            MotorManager targetManager = target.GetComponent<MotorManager>();
            if (targetManager == null)
            {
                Debug.LogError($"[MotorBehaviours] Critical Error: Target '{target.name}' in Pursue contains no MotorManager.");
                Debug.Break();
                return Vector3.zero;
            }

            // target's velocity is provided by the target's MotorManager.
            Vector3 targetVelocity = targetManager.currentVelocity;
            
            return MB_Pursue.GetDesiredVelocity(me, target.transform.position, targetVelocity, maxPredictionTime, out futurePosition);
        }

        // Math is done in this method. Also available for external calls (delegation)
        // Modified to include an 'out' parameter to bubble up the future position
        public static Vector3? GetDesiredVelocity(MotorManager me, Vector3 targetPosition, Vector3 targetVelocity, float maxPredictionTime, out Vector3 futurePosition)
        {
            Vector3 directionToTarget = targetPosition - me.transform.position;
            float distanceToTarget = directionToTarget.magnitude;

            // PREDICT TIME TO TARGET
            // We use me.maxSpeed instead of current velocity to avoid division by zero
            // and to ensure a stable prediction even if the agent is currently stopped.
            float predictedTimeToTarget = 0f;
            if (me.maxSpeed > 0.001f)
            {
                predictedTimeToTarget = distanceToTarget / me.maxSpeed;
            }

            // Cap the prediction time so the agent doesn't predict too far into the future
            if (predictedTimeToTarget > maxPredictionTime)
            {
                predictedTimeToTarget = maxPredictionTime;
            }

            // CALCULATE FUTURE POSITION
            futurePosition = targetPosition + (targetVelocity * predictedTimeToTarget);
            
            // EXPLICIT DELEGATION TO SEEK
            // We mathematically delegate the actual steering calculation to SB_Seek
            return MB_Seek.GetDesiredVelocity(me, futurePosition);
        }

        // --- Gizmo Drawing ---
        private void OnDrawGizmos()
        {
            // Only draw while playing, if the inspector checkbox is true, and we have a valid calculated position
            if (showGizmos && Application.isPlaying && shouldDrawGizmo)
            {
                Gizmos.color = Color.red;
                
                // Adjust this value to make the cross bigger or smaller
                float crossSize = 2f; 

                // Draw a 3D cross at the future position (X, Y, and Z axes)
                Gizmos.DrawLine(futurePositionForGizmo - Vector3.right * crossSize, futurePositionForGizmo + Vector3.right * crossSize);
                Gizmos.DrawLine(futurePositionForGizmo - Vector3.up * crossSize, futurePositionForGizmo + Vector3.up * crossSize);
                Gizmos.DrawLine(futurePositionForGizmo - Vector3.forward * crossSize, futurePositionForGizmo + Vector3.forward * crossSize);
            }
        }
    }
}