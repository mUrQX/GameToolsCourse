using UnityEngine;
public class PhysicsLayerSetup : MonoBehaviour
{
    public static void Configure()
    {
        int p=LayerMask.NameToLayer("Player"), w=LayerMask.NameToLayer("World"), d=LayerMask.NameToLayer("DynamicObject"), i=LayerMask.NameToLayer("Pickup"), h=LayerMask.NameToLayer("Hazard");
        if(p<0||w<0||d<0||i<0||h<0)return;
        Physics.IgnoreLayerCollision(p,w,false); Physics.IgnoreLayerCollision(p,d,false); Physics.IgnoreLayerCollision(p,i,false); Physics.IgnoreLayerCollision(p,h,false);
        Physics.IgnoreLayerCollision(i,i,true); Physics.IgnoreLayerCollision(i,w,true); Physics.IgnoreLayerCollision(h,w,true);
    }
}
