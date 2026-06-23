using UnityEngine;

// Включение/отключение коллайдера оружия
public class WeaponHandler : MonoBehaviour
{
    [SerializeField] GameObject weaponLogic;
    
    public void EnableWeapon()
    {
        weaponLogic.SetActive(true);
    }

    public void DisableWeapon()
    {
        weaponLogic.SetActive(false);
    }
}
