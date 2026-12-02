using System.Collections.Generic;
using UnityEngine;

public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private float _radiusGrowAmount = 1.0f;
    [SerializeField] private Collider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;

    // Add a member variable to represent a LIST of all of the Collectable 
    //      objects we've collected named _katamariCollection.
    // Then, uncomment the code in SetSpherePosition().
    private List<Collectable> _katamariCollection;
    private bool _canEject = true;
    private float _ejectCooldown = 0.5f;
    // ------------------------------------------------------------------------
    // There's probably a member variable you need to declare in a built-in
    //      Unity method that runs once, before Update starts...
    private void Start()
    {
        _katamariCollection = new List<Collectable>();
    }

    // ------------------------------------------------------------------------
    private void OnTriggerEnter(Collider otherCollider)
    {
        Debug.Log("Trigger detected: " + otherCollider.name);

        // Check if we hit an Obstacle
        if (otherCollider.CompareTag("Obstacle") && _canEject)
        {

            if (_katamariCollection.Count > 0)
            {
                _canEject = false;
                // Grab a random collectable from the Katamari
                int randomIndex = Random.Range(0, _katamariCollection.Count);
                Collectable droppedItem = _katamariCollection[randomIndex];

                // Remove it from the collection
                _katamariCollection.RemoveAt(randomIndex);

                // Drop the collectable
                Debug.Log("Dropping one collectable");
                droppedItem.Drop();

                // Shrink the Katamari sphere
                _sphereTransform.localScale -= Vector3.one * _radiusGrowAmount;

                // Update the sphere position
                SetSpherePosition();

                // Play the unequip sound
                _unequipAudioSource.Play();

                Invoke(nameof(ResetEject), _ejectCooldown);
            }

            return;
        }

        // Find the Collectable component
        Collectable collectable = otherCollider.GetComponent<Collectable>();

        if (collectable != null &&
            otherCollider.bounds.extents.magnitude <= _katamariCollider.bounds.extents.magnitude)
        {
            // Grow the sphere
            _sphereTransform.localScale += Vector3.one * _radiusGrowAmount;

            SetSpherePosition();

            // Add the collectable to our list
            _katamariCollection.Add(collectable);

            // Collect the object
            collectable.Collect();

            _equipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    private void ResetEject()
    {
        _canEject = true;
    }

    // ------------------------------------------------------------------------
    // Uncomment this method by removing the /* and */ AFTER you've added the
    //      _katamariCollection member variable.
    // You don't need to code anything else in this method :)
    // This method sets up the sphere to be in the corret position in front
    //      of the player, and ensures all of the objects inside the katamari
    //      remain in its center.
    
    private void SetSpherePosition ()
    {
        // place the sphere in front of the player
        _sphereTransform.position = transform.parent.position +
                transform.parent.up * _sphereTransform.lossyScale.x/2.0f +
                transform.parent.forward * (_sphereTransform.lossyScale.x/2.0f + 1.0f);

        // move all of the katamari objects to the new katamari center
        foreach(Collectable collectable in _katamariCollection)
        {
            if(collectable != null)
            {
                collectable.transform.position = _sphereTransform.position;   
            }
            else
            {
                Debug.LogError("null item in katamari collectables list");
            }
        }
    }
    
}
