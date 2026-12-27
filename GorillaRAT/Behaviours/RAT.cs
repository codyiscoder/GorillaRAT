using System.IO;
using System.Reflection;
using UnityEngine;
using BepInEx;
using BepInEx.Configuration;

namespace GorillaRAT.Behaviours
{
    internal class RAT : MonoBehaviour
    {
        private GameObject obj;
        private Rigidbody body;
        private Collider solid;
        private ConfigEntry<bool> useTriggers;
        private Transform holder;
        private Vector3 lastPosition, throwVelocity;
        private bool leftWasGripping, rightWasGripping;
        private bool leftTouching, rightTouching;

        public static GameObject rat()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("GorillaRAT.Resources.rat"))
            {
                AssetBundle bundle = AssetBundle.LoadFromStream(stream);
                GameObject instance = Instantiate(bundle.LoadAsset<GameObject>("rat"));
                bundle.Unload(false);

                return instance;
            }
        }

        public void Start()
        {
            var config = new ConfigFile(Path.Combine(Paths.ConfigPath, "GorillaRAT.cfg"), true);
            useTriggers = config.Bind("Controls", "UseTriggers", false, "true = hold with triggers, false = hold with grips");

            obj = rat();

            foreach (Transform part in obj.GetComponentsInChildren<Transform>())
                part.gameObject.layer = LayerMask.NameToLayer("Prop");

            solid = obj.GetComponentInChildren<Collider>();
            solid.excludeLayers = LayerMask.GetMask("Gorilla Head", "Gorilla Hand");

            BoxCollider trigger = solid.gameObject.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size *= 1.2f;
            trigger.includeLayers = (1 << GorillaTagger.Instance.leftHandTriggerCollider.layer) | (1 << GorillaTagger.Instance.rightHandTriggerCollider.layer);

            obj.AddComponent<RATTrigger>().rat = this;

            body = obj.AddComponent<Rigidbody>();
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            obj.transform.position = new Vector3(-66.5336f, 11.9073f, -82.4398f);
            obj.transform.localScale = Vector3.one * 0.25f;
        }

        public void Update()
        {
            var input = ControllerInputPoller.instance;
            bool rightSecondary = input.rightControllerSecondaryButton;
            bool leftGripping = (useTriggers.Value ? input.leftControllerIndexFloat : input.leftControllerGripFloat) > 0.5f;
            bool rightGripping = (useTriggers.Value ? input.rightControllerIndexFloat : input.rightControllerGripFloat) > 0.5f;

            if (rightSecondary)
            {
                Transform head = GorillaTagger.Instance.headCollider.transform;

                obj.transform.position = head.position + head.forward;
                obj.transform.rotation = Quaternion.LookRotation(head.forward);
            }

            if (leftGripping && !leftWasGripping && leftTouching)
                grab(GorillaTagger.Instance.leftHandTransform);

            if (rightGripping && !rightWasGripping && rightTouching)
                grab(GorillaTagger.Instance.rightHandTransform);

            if (holder != null)
            {
                throwVelocity = Vector3.Lerp(throwVelocity, (holder.position - lastPosition) / Mathf.Max(Time.deltaTime, 0.0001f), 0.4f);
                lastPosition = holder.position;

                bool stillHolding = holder == GorillaTagger.Instance.leftHandTransform
                                                ? leftGripping
                                                : rightGripping;

                if (!stillHolding)
                {
                    holder = null;
                    obj.transform.SetParent(null, true);

                    solid.enabled = true;

                    body.isKinematic = false;
                    body.linearVelocity = throwVelocity;
                }
            }

            leftWasGripping = leftGripping;
            rightWasGripping = rightGripping;
        }


        public void Touch(Collider other, bool touching)
        {
            if (other.gameObject == GorillaTagger.Instance.leftHandTriggerCollider) 
                leftTouching = touching;

            if (other.gameObject == GorillaTagger.Instance.rightHandTriggerCollider) 
                rightTouching = touching;
        }


        private void grab(Transform hand)
        {
            holder = hand;
            lastPosition = hand.position;
            throwVelocity = Vector3.zero;

            solid.enabled = false;

            body.isKinematic = true;
            obj.transform.SetParent(hand, true);
        }
    }


    internal class RATTrigger : MonoBehaviour
    {
        public RAT rat;

        private void OnTriggerEnter(Collider other) => rat.Touch(other, true);
        private void OnTriggerExit(Collider other) => rat.Touch(other, false);
    }
}