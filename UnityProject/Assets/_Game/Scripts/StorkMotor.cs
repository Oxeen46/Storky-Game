using UnityEngine;

namespace Storky
{
    // Yürüyüş, uçuş, kanat vuruşu, updraft, dayanıklılık ve iniş
    public sealed class StorkMotor
    {
        // Bağlantılar
        readonly StorkPrototype p;
        readonly StorkInput input;
        readonly CharacterController body;
        readonly Transform transform;
        readonly Vector3 spawn;
        readonly float spawnYaw;

        // Hareket durumu
        public Vector3 velocity;
        public float heading, flightPitch, rollAngle;
        public float airSpeed, stamina, distance, flapCooldown, flapVisual, launchTime, liftImpulse;
        public float updraftAcceleration;
        public float groundSpeed, rollVelocity, diveCharge, recoveryRemaining, recoveryLiftAmount;
        public float warningTime;
        public string mode = "Idle";
        public bool airborne;

        public StorkMotor(StorkPrototype owner, StorkInput controls, CharacterController characterBody)
        {
            p = owner; input = controls; body = characterBody; transform = owner.transform;
            spawn = transform.position; spawnYaw = transform.eulerAngles.y; heading = spawnYaw;
            stamina = p.staminaCapacity;
        }

        // Kare başına hareket
        public void Tick(Vector2 move, float dt, float cameraYaw)
        {
            flapCooldown=Mathf.Max(0,flapCooldown-dt);flapVisual=Mathf.Max(0,flapVisual-dt);launchTime=Mathf.Max(0,launchTime-dt);
            bool grounded=body.isGrounded;
            if(!airborne && !grounded && velocity.y < -2.5f) // Walking off a roof enters glide.
            {airborne=true;airSpeed=Mathf.Max(p.stallSpeed, new Vector2(velocity.x,velocity.z).magnitude);flightPitch=-8;}
            if(input.Flap.WasPressedThisFrame()) TryFlap();
            Vector3 before=transform.position;
            if(airborne) SimulateFlight(move,dt);
            else SimulateGround(move,grounded,dt,cameraYaw);
            var flags=body.Move(velocity*dt);
            Vector3 displacement=transform.position-before;
            distance+=displacement.magnitude;
            groundSpeed=airborne?0:Vector3.ProjectOnPlane(displacement,Vector3.up).magnitude/Mathf.Max(dt,.0001f);
            // Charge only from actual descent, never from tapping the dive button.
            if(airborne && recoveryRemaining<=0 && flightPitch < -20 && displacement.y < 0)
                diveCharge=Mathf.Min(1,diveCharge-displacement.y/35f);
            else if(airborne && flightPitch > -10) diveCharge=Mathf.Max(0,diveCharge-.045f*dt);
            if(airborne && launchTime<=0 && velocity.y<=0 && (flags & CollisionFlags.Below)!=0)
            {
                airborne=false;velocity.y=-2;airSpeed=0;rollAngle=0;rollVelocity=0;flightPitch=0;liftImpulse=0;
                diveCharge=0;recoveryRemaining=0;recoveryLiftAmount=0;
            }
            // Walls are forgiving: shed speed and slide instead of killing the bird.
            if(airborne && (flags & CollisionFlags.Sides)!=0) airSpeed=Mathf.Max(p.stallSpeed*.65f,airSpeed-18*dt);
            if(!airborne) stamina=Mathf.Min(p.staminaCapacity,stamina+p.groundRecovery*dt);
            transform.rotation=Quaternion.Euler(0,heading,0);
        }

        // Yürüyüş, uçuş ve kanat vuruşu
        void SimulateGround(Vector2 move,bool grounded,float dt,float cameraYaw)
        {
            Vector3 direction=Quaternion.Euler(0,cameraYaw,0)*new Vector3(move.x,0,move.y);
            velocity.x=direction.x*p.walkSpeed;velocity.z=direction.z*p.walkSpeed;
            velocity.y=grounded?-2:velocity.y-18*dt;
            if(direction.sqrMagnitude>.01f) heading=Mathf.LerpAngle(heading,Mathf.Atan2(direction.x,direction.z)*Mathf.Rad2Deg,1-Mathf.Exp(-12*dt));
            mode=move.sqrMagnitude>.01f?"Walk":"Idle";
        }

        void SimulateFlight(Vector2 move,float dt)
        {
            bool diving=input.Dive.IsPressed() && launchTime<=0;
            float rollInput=input.Roll.ReadValue<float>();
            rollVelocity=Mathf.MoveTowards(rollVelocity,rollInput*p.rollRate,1000*dt);
            rollAngle=Mathf.Repeat(rollAngle+rollVelocity*dt+180,360)-180;
            // W/left stick forward lowers the nose. Looking around never steers the bird.
            flightPitch-=move.y*p.pitchRate*dt;
            if(Mathf.Abs(move.y)<.08f && !diving)flightPitch=Mathf.MoveTowards(flightPitch,-4,6*dt);
            if(diving)flightPitch=Mathf.MoveTowards(flightPitch,-64,75*dt);
            flightPitch=Mathf.Clamp(flightPitch,-78,65);
            float authority=Mathf.Lerp(.45f,1,Mathf.InverseLerp(p.stallSpeed,22,airSpeed));
            // Air Roll rotates around the torso/forward axis; it never adds an orbit or yaw.
            heading += move.x * p.turnRate * p.Settings.turnSensitivity * authority * dt;
            recoveryRemaining=Mathf.Max(0,recoveryRemaining-dt);
            if(!diving && recoveryRemaining<=0 && diveCharge>=.15f && airSpeed>12 && (move.y<-.1f || flightPitch>-12))
            {
                float charge=diveCharge;diveCharge=0;
                airSpeed=Mathf.Min(p.maxAirSpeed,airSpeed+charge*p.recoverySpeedImpulse);
                recoveryLiftAmount=charge*p.recoveryLift;recoveryRemaining=p.recoveryDuration;
            }
            // Gravity exchanges height for airspeed; drag dissipates energy.
            float gravityAlongNose=-Mathf.Sin(flightPitch*Mathf.Deg2Rad)*9.81f;
            if(gravityAlongNose<0 && recoveryRemaining>0)gravityAlongNose*=.55f;
            airSpeed+=(gravityAlongNose-.06f-.00035f*airSpeed*airSpeed)*dt;
            airSpeed=Mathf.Clamp(airSpeed,4,p.maxAirSpeed);
            float stall=1-Mathf.InverseLerp(4,p.stallSpeed,airSpeed);
            if(stall>.1f)flightPitch=Mathf.MoveTowards(flightPitch,-22,stall*30*dt);
            Vector3 forward=Quaternion.Euler(-flightPitch,heading,0)*Vector3.forward;
            float sink=Mathf.Lerp(1.1f,.2f,Mathf.InverseLerp(14,32,airSpeed))+stall*6;
            liftImpulse=Mathf.MoveTowards(liftImpulse,0,3*dt);
            float recoverySupport=recoveryLiftAmount*Mathf.Clamp01(recoveryRemaining/Mathf.Max(.01f,p.recoveryDuration));
            Vector3 desired=forward*airSpeed+Vector3.up*(liftImpulse+recoverySupport-sink);
            velocity=Vector3.Lerp(velocity,desired,1-Mathf.Exp(-5*dt));
            velocity.y+=updraftAcceleration*dt;
            if(flapVisual<=0)stamina=Mathf.Min(p.staminaCapacity,stamina+p.glideRecovery*dt);
            mode=launchTime>0?"Takeoff":diving?"Dive":flapVisual>0?"Fly":"Glide";
        }

        public bool TryFlap()
        {
            if (p.Paused) return false;
            if (stamina < p.flapCost)
            {
                warningTime = .48f;
                return false;
            }
            if (flapCooldown > 0) return false;
            stamina-=p.flapCost;flapCooldown=.38f;flapVisual=.42f;
            if(!airborne)
            {
                airborne=true;launchTime=.65f;airSpeed=p.flightSpeed+p.flapSpeedImpulse*.35f;flightPitch=15;rollAngle=0;rollVelocity=0;
                velocity=Quaternion.Euler(0,heading,0)*Vector3.forward*airSpeed+Vector3.up*5;
                liftImpulse=5;
            }
            else
            {
                float addedSpeed=Mathf.Min(p.flapSpeedImpulse,p.maxAirSpeed-airSpeed);
                airSpeed+=addedSpeed;liftImpulse=Mathf.Min(6,liftImpulse+p.flapLiftImpulse);
                velocity+=Quaternion.Euler(-flightPitch,heading,0)*Vector3.forward*(addedSpeed*.65f);
            }
            return true;
        }

        // Updraft
        public void AddUpdraft(float acceleration) {updraftAcceleration=Mathf.Clamp(acceleration,0,2);}
        public void ClearUpdraft() {updraftAcceleration=0;}

        // Başlangıç konumuna dönüş
        public void Reset()
        {
            body.enabled=false;transform.SetPositionAndRotation(spawn,Quaternion.Euler(0,spawnYaw,0));body.enabled=true;
            velocity=Vector3.zero;airborne=false;launchTime=0;airSpeed=0;rollAngle=0;flightPitch=0;liftImpulse=0;updraftAcceleration=0;
            groundSpeed=0;rollVelocity=0;diveCharge=0;recoveryRemaining=0;recoveryLiftAmount=0;
            stamina=p.staminaCapacity;flapCooldown=0;flapVisual=0;heading=spawnYaw;distance=0;mode="Idle";
        }
    }
}
