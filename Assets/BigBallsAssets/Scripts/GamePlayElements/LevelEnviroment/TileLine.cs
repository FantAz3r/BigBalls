using System.Collections.Generic;
using UnityEngine;

namespace BigBalls.GameplayObjects
{
    public class TileLine : MonoBehaviour
    {
        [SerializeField] private List<FloorBox> _boxes = new List<FloorBox>();
        public IReadOnlyList<FloorBox> Boxes => _boxes;

        private void Awake()
        {
            _boxes.Clear();

            foreach (Transform child in transform)
            {
                if(child.TryGetComponent(out FloorBox box))
                    _boxes.Add(box);
            }
        }
    }
}