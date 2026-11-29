using UnityEngine;
using UnityEngine.InputSystem;

namespace Storky
{
    // Takip kamerası: yaw/pitch, çarpışma, FOV ve önizleme
    public sealed class StorkCamera
    {
        // Bağlantılar ve durum
        readonly StorkPrototype p;
        readonly StorkMotor motor;
        public float cameraYaw, cameraPitch = 17f;
        Vector3 cameraAnchor;
        bool anchorReady;
        float cameraLength = 6f;

        public StorkCamera(StorkPrototype owner, StorkMotor playerMotor, float startYaw)
        {
            p = owner; motor = playerMotor; cameraYaw = startYaw;
        }

        // Bakış girdisi
        internal void ReadLook(StorkInput input, FlightSettings settings, float dt)
        {
            Vector2 cameraInput=input.Look.ReadValue<Vector2>();
            cameraInput *= input.Look.activeControl?.device is Gamepad ? settings.stickSensitivity : settings.mouseSensitivity;
            if (settings.invertY) cameraInput.y = -cameraInput.y;
            if(input.Look.activeControl?.device is Gamepad) {cameraYaw+=cameraInput.x*125*dt;cameraPitch-=cameraInput.y*95*dt;}
            else {cameraYaw+=cameraInput.x*.12f;cameraPitch-=cameraInput.y*.12f;}
            cameraPitch=Mathf.Clamp(cameraPitch,-55,78);
        }

        // Kamera takibi ve önizleme
        public void PreviewCamera()
        {
            if (p.Paused && p.followCamera) PositionCamera(true);
        }

        public void PositionCamera(bool preview)
        {
            var followCamera = p.followCamera;
            var settings = p.Settings;
            float dt=Mathf.Min(Time.deltaTime,.05f);
            Vector3 target=p.transform.position+Vector3.up*settings.Height;
            const float followRate = 69;
            cameraAnchor = !anchorReady || preview ? target : Vector3.Lerp(cameraAnchor, target, 1-Mathf.Exp(-followRate*dt));
            anchorReady = true;
            Vector3 back=Quaternion.Euler(cameraPitch,cameraYaw,0)*Vector3.back;
            float speedFraction = motor.airborne ? Mathf.InverseLerp(p.flightSpeed,p.maxAirSpeed,motor.airSpeed) : 0;
            Vector3 offset = cameraAnchor-target + back*(settings.Distance + speedFraction*settings.SpeedDistance);
            float desiredLength=offset.magnitude;
            if (desiredLength > .001f) back = offset / desiredLength;
            if(Physics.SphereCast(target,.22f,back,out RaycastHit hit,desiredLength,p.environmentMask,QueryTriggerInteraction.Ignore))desiredLength=Mathf.Max(.4f,hit.distance-.15f);
            cameraLength=preview || desiredLength<cameraLength?desiredLength:Mathf.Lerp(cameraLength,desiredLength,1-Mathf.Exp(-7*dt));
            Vector3 pos=target+back*cameraLength;
            pos.y=Mathf.Max(p.seaLevel+.3f,pos.y);
            Vector3 forward = target - pos;
            followCamera.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(forward.sqrMagnitude > .000001f ? forward : -back));
            float targetFov = 62 + (motor.airborne ? Mathf.Lerp(3,16,motor.airSpeed/p.maxAirSpeed) : 0);
            followCamera.fieldOfView=preview ? targetFov : Mathf.Lerp(followCamera.fieldOfView,targetFov,1-Mathf.Exp(-3*dt));
        }

        // Başlangıç konumuna dönüş
        public void Reset(float startYaw)
        {
            anchorReady=false;cameraYaw=startYaw;cameraPitch=17;
        }
    }
}
