using UnityEngine;
using System.Linq;
using System.Collections.Generic;

/*
    Default value
        ScreenEdge = 30
        ViewRange = 5
        ProtectRange = 2
        Cohesion = 0.005
        Align = 0.05
        Sepration = 1
        MinSpeed = 5
        MaxSpeed = 10
        Turn = 0.5
*/

/*
    This version has more bird like behaviuour
    Another test value
        ScreenEdge = 30
        ViewRange = 5
        ProtectRange = 2
        Cohesion = 0.002
        Align = 0.02
        Avoid = 2
        MinSpeed = 20
        MaxSpeed = 30
        Turn = 0.5
*/

public class MFlocking : MonoBehaviour
{
    public float screenEdge = 30f;
    public float viewRange = 5f;
    public float protectRange = 2f;
    public float cohesionForce = 0.005f;
    public float alignForce = 0.05f;
    public float avoidForce = 1f;
    public float minSpeed = 5f;
    public float maxSpeed = 10f;
    public float turn = 0.5f;


    [HideInInspector] public Vector2 velocity;
    private Vector2 Position {
        get {
            return gameObject.transform.position;
        }
        set {
            gameObject.transform.position = value;
        }
    }

    private void Start()
    {
        float angle = Random.Range(0, 2 * Mathf.PI);
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * minSpeed; // setting up the initial direction
    }

    private void Update()
    {
        var boidColliders = Physics2D.OverlapCircleAll(Position, viewRange); //checking all the neighbour colliders
        var boids = boidColliders.Select(o => o.GetComponent<MFlocking>()).ToList(); //converting to a list
        boids.Remove(this); //removing itself

        Vector2 newVelocity = Flock(boids);
        UpdateBoids(newVelocity);
        WrapAround();
    }

    public Vector2 Flock(IEnumerable<MFlocking> boids)
    {
        Vector2 avgPosition = Vector2.zero;
        Vector2 avgVelocity = Vector2.zero;
        Vector2 avgDirection = Vector2.zero;
        // Vector2 predVel = Vector2.zero;
        int neighbour = 0;

        foreach(MFlocking boid in boids)
        {
            var dist = Vector2.Distance(Position, boid.Position);
            if(dist <= protectRange)
            {
                avgDirection += Position - boid.Position;
            }else
            {
                avgPosition += boid.Position;
                avgVelocity += boid.velocity;
                neighbour += 1;
            }
        }
        
        //for predators only, add predAvoidanceForce variable with default value = .00005[Experiment with the value],  comment line below
        /*
        for(int i = 0; i< predators.count; i++)
        {
            var dist = Position - predators[i].Position;
            if(dist < predAverageDist)
            {
                predVel += Position - predators[i].Position;
            }
        }
        var finalPredPos = predVel * predAvoidanceForce; // add finalPredPos to the return value as well
        */

        if(neighbour > 0)
        {
            var newPos = avgPosition / neighbour;
            var newVel = avgVelocity /  neighbour;

            avgPosition = newPos - Position;
            avgVelocity = newVel - velocity;
        }

        return avgDirection * avoidForce + avgVelocity * alignForce + avgPosition * cohesionForce;
    }

    public void UpdateBoids(Vector2 newVelocity)
    {
        velocity += newVelocity;
        velocity = LimitSpeed(velocity);
        Position += velocity * Time.deltaTime;
        var angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }

    public Vector2 LimitSpeed(Vector2 vel)
    {
        var speed = vel.x * vel.x + vel.y * vel.y;
        if(speed * speed  > maxSpeed * maxSpeed)
        {
            vel = vel.normalized * maxSpeed;
        }
        if(speed * speed < minSpeed * minSpeed)
        {
            vel = vel.normalized * minSpeed;
        }

        return vel;
    }

    private void WrapAround()
    {
        //turn the boids when it reaches to the screen edge
        var currentVel = velocity;

        if(Position.x < -screenEdge)
        {
            currentVel.x += turn;
        }
        if(Position.x > screenEdge)
        {
            currentVel.x -= turn;
        }
        if(Position.y < -screenEdge)
        {
            currentVel.y += turn;
        }
        if(Position.y > screenEdge)
        {
            currentVel.y -= turn;
        }

        var newDir = velocity - currentVel;
        velocity -= newDir.normalized;
    }
}