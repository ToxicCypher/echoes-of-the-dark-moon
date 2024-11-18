using UnityEngine;
using UnityEngine.InputSystem;

public class FreemoveState : IHeroState
{
    InputAction analog_left, INTERACT;
    bool buttonSouth;
    float angularVelocity = 0;
    float targetDirection = 0;
    float grav_velocity, vectorVelocity, currentVectorVelocity;
    Vector3 heroColGravity;
    RaycastHit hitInfo, materialInfo, ladderObject;
    const float DAMPING = 0.25f;
    Material surface;

    public void EnterState(Hero hero)
    {
        Debug.Log("Freemove state active.");
        // Initialize state behaviour
    }

    public void UpdateState(Hero hero)
    {
        bool scGrounded = Physics.SphereCast(hero.transform.position, hero.heroCol.radius * 0.75f, -hero.transform.up, out hitInfo, 1f);
        bool detectGround = Physics.Raycast(hero.transform.position - new Vector3(0,0.85f,0), -hero.transform.up, out materialInfo, 1.0f);
        float slopeAngle = Mathf.Acos(Vector3.Dot(hitInfo.normal, hero.transform.up)) * Mathf.Rad2Deg;
        bool ladderDetect = Physics.Raycast(hero.transform.position + hero.transform.forward * hero.heroCol.radius * 0.5f, hero.transform.forward, out ladderObject, 0.25f);
        
        float dampMod = 1;
        float dampAngleMod = 1;
        float speedMod = 1;
        
        if(detectGround)
        {
            surface = DetectMaterial(materialInfo);

            if(GlobalObjectController.MaterialManager.IsIceMaterial(surface))
            {
                dampMod = 4;
                dampAngleMod = 2;
            }
            else if (GlobalObjectController.MaterialManager.IsMudMaterial(surface))
            {
                dampMod = 0.5f;
                dampAngleMod = 2;
                speedMod = 0.45f;
            }
        } 
        else
        {
            dampMod = 1;
            dampAngleMod = 1;
            speedMod = 1;
        }
        
        if(ladderDetect & GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).magnitude > 0.66f && Time.time > hero.ladderExitTime + 1)
        {
            if(ladderObject.transform.CompareTag("Ladder") && detectGround)
            {
                if (ladderObject.transform.TryGetComponent<Ladder>(out Ladder l))
                {
                    hero.currentLadder = l;
                    hero.TransitionToState(hero.ladderState);
                }
            }
        }

        if(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).sqrMagnitude > 0.05f)
        {
            targetDirection = Mathf.Atan2(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).x, GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).y) * Mathf.Rad2Deg + hero.camera_transform.eulerAngles.y;
        }
        
        if(hero.movement.magnitude > 3.5f & !detectGround)
        {
            hero.TransitionToState(hero.jumpState);
        }
        else if(!detectGround & !hero.heroCol.isGrounded)
        {
            hero.TransitionToState(hero.fallState);
        }
        
        if(MovementInput(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE)) != 0)
            grav_velocity = -2 * GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).sqrMagnitude;
        else
            grav_velocity = -1;

        heroColGravity.y = grav_velocity;

        float direction = Mathf.SmoothDampAngle(hero.transform.eulerAngles.y, targetDirection, ref angularVelocity, 0.1f * dampAngleMod);
        
        hero.transform.rotation = Quaternion.Euler(hero.transform.rotation.eulerAngles.x, direction, hero.transform.eulerAngles.z);

        vectorVelocity = Mathf.SmoothDamp(vectorVelocity, MovementInput(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE)), ref currentVectorVelocity, DAMPING * dampMod);
        hero.movement = vectorVelocity * hero.speed * speedMod * hero.transform.forward;

        if(slopeAngle < hero.heroCol.slopeLimit)
        hero.movement = Vector3.ProjectOnPlane(hero.movement, hitInfo.normal.normalized);

        // Draw motion vector sum
        Debug.DrawRay(hero.transform.position, hero.movement * 0.25f, Color.blue);

        // Draw Y vector sum
        Debug.DrawRay(hero.transform.position, new Vector3(0, grav_velocity, 0) * 0.25f, Color.red);

        // Draw sum of ForceGenerators
        Debug.DrawRay(hero.transform.position, hero.additionalForces * 0.25f, Color.green);

        hero.heroCol.Move(Time.deltaTime * (hero.movement + hero.additionalForces + heroColGravity));
    }
    
    float MovementInput(Vector2 input)
    {        
        if(input.sqrMagnitude >= 0.125f)
            return input.sqrMagnitude;
        else
            return 0;
    }

    public Material DetectMaterial(RaycastHit hit)
    {
        if (hit.collider == null) return null;

        Material[] materials;
        MeshRenderer o;
        
        if(hit.collider.TryGetComponent(out o))
        {
            materials = o.sharedMaterials;
        }
        else
        {
            return null;
        }

        var index = hit.triangleIndex;

        var mesh = hit.collider.GetComponent<MeshFilter>().mesh;
        
        var subMeshIndex = MeshUtils.GetSubMeshIndex(mesh, index);
        
        return materials[subMeshIndex];
    }

    public void ExitState(Hero hero)
    {
        hero.lastVelocity = hero.movement;
    }
}