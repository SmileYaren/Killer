using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Room
{
    
    public class RoomAgent : MonoBehaviour
    {

        public int roomID;
        private GameObject min;
        private GameObject max;

        private GameObject door;

        private void Awake()
        {
            min = transform.Find("min").gameObject;
            max = transform.Find("max").gameObject;
            door = transform.Find("door").gameObject;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            door.gameObject.SetActive(false);
        }
        public Vector2 RandomPoint()
        {
            float x = Random.Range(min.transform.position.x, max.transform.position.x);
            float y = Random.Range(min.transform.position.y, max.transform.position.y);
            return new  Vector2(x, y);
        }

        public void OpenDoor()
        {
            door.gameObject.SetActive(true);
        }

        public void CloseDoor()
        {
            door.gameObject.SetActive(false);
        }
        // Update is called once per frame
        void Update()
        {
        
        }
    }
}