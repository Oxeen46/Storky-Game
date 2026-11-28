using UnityEngine;

namespace Storky
{
    // Animatör geçişleri ve uçuş sırasındaki gövde pozu
    public sealed class StorkAnimation
    {
        // Bağlantılar ve durum
        readonly StorkPrototype p;
        readonly StorkMotor motor;
        readonly Transform visual;
        readonly Animator animator;
        readonly Quaternion initialVisual;
        readonly Vector3 visualRestPosition;
        readonly Transform bodyBone;
        string state = "";
        readonly int diveHash, flyHash, glideHash, walkHash, takeoffHash, idleHash;

        public Vector3 VisualBodyCenter => bodyBone ? bodyBone.position : p.transform.position;

        public StorkAnimation(StorkPrototype owner, StorkMotor playerMotor)
        {
            p = owner; motor = playerMotor; visual = p.visual; animator = p.animator;
            if (visual) {initialVisual = visual.localRotation; visualRestPosition=visual.localPosition;}
            if (animator)
                foreach(var t in animator.GetComponentsInChildren<Transform>())
                    if(t.name=="Body") {bodyBone=t;break;}
            if (animator) animator.applyRootMotion = false;
            idleHash=Animator.StringToHash("Idle"); walkHash=Animator.StringToHash("Walk");
            takeoffHash=Animator.StringToHash("Takeoff"); flyHash=Animator.StringToHash("Fly");
            glideHash=Animator.StringToHash("Glide"); diveHash=Animator.StringToHash("Dive");
        }

        // Animatör güncellemesi
        public void UpdateAnimation(float input)
        {
            if(!animator)return;
            if(!motor.airborne)motor.mode=motor.groundSpeed>.04f?"Walk":"Idle";
            string mode=motor.mode;
            int hash=mode=="Walk"?walkHash:mode=="Takeoff"?takeoffHash:mode=="Dive"?diveHash:mode=="Fly"?flyHash:mode=="Glide"?glideHash:idleHash;
            if(state!=mode){animator.CrossFadeInFixedTime(hash,.16f);state=mode;}
            // Use distance actually travelled: blocked movement does not keep walking in place.
            animator.speed=mode=="Walk"?motor.groundSpeed/Mathf.Max(.01f,p.walkCycleSpeed):mode=="Takeoff"?3.2f:1;
        }

        // Gövde pozu
        public void ApplyBodyPose()
        {
            if(!visual)return;
            // Animator has now evaluated. Anchor the current torso pose while rotating its mesh.
            visual.localPosition=visualRestPosition;visual.localRotation=initialVisual;
            if(!motor.airborne)return;
            Vector3 pivot=bodyBone?visual.InverseTransformPoint(bodyBone.position):new Vector3(0,.76f,-.14f);
            Quaternion orientation=Quaternion.AngleAxis(-motor.flightPitch,Vector3.right)*Quaternion.AngleAxis(-motor.rollAngle,Vector3.forward);
            visual.localRotation=orientation*initialVisual;
            visual.localPosition=visualRestPosition+initialVisual*pivot-visual.localRotation*pivot;
        }

        // Başlangıç konumuna dönüş
        public void ResetPose()
        {
            if(visual){visual.localPosition=visualRestPosition;visual.localRotation=initialVisual;}
        }
    }
}
