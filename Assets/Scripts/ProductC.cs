using UnityEngine;

public class ProductC : MonoBehaviour, IProduct
{
    [SerializeField]
    private string m_ProductName = "ProductC";
    public string ProductName { get => m_ProductName; set => m_ProductName = value; }

    [SerializeField] private float spinSpeed;
    private Rigidbody m_rigidbody;

    public void Initialize()
    {
        // Add any unique set up logic here
        gameObject.name = m_ProductName;
        
        // m_rigidbody = GetComponentInChildren<Rigidbody>();
        // if (m_rigidbody == null)
        //     return;

        // m_rigidbody.AddTorque(new Vector3(0, 0, spinSpeed));
    }

    void Update()
    {
        transform.Rotate(0, 0, spinSpeed * Time.deltaTime);
    }
}
