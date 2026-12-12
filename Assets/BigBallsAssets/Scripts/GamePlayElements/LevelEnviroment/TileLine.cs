using System.Collections.Generic;
using UnityEngine;

namespace BigBalls.GameplayObjects
{
    public class TileLine : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _boxes = new List<GameObject>();
        public IReadOnlyList<GameObject> Boxes => _boxes;
    }
}