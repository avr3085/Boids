using UnityEngine;

[CreateAssetMenu(fileName = "BoidsData", menuName ="DataSO/Boids")]
public class BoidsDataSO : ScriptableObject
{
    [Range(1, 300)] public int boidsCount = 100;
}