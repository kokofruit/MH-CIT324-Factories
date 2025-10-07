using UnityEngine;

public class ConcreteFactoryC : Factory
{
    [SerializeField] private ProductC m_productPrefab;

    public override IProduct GetProduct(Vector3 position)
    {
        // Create new gameobject
        Vector3 spawnPosition = new(position.x, m_productPrefab.transform.position.y, position.z);
        GameObject productInstance = Instantiate(m_productPrefab.gameObject, spawnPosition, m_productPrefab.transform.rotation);
        ProductC newProduct = productInstance.GetComponent<ProductC>();

        // Initialize product via interface/script
        newProduct.Initialize();

        // Debug statement
        Debug.Log(GetLog(newProduct));

        // Return new product
        return newProduct;
    }
}
