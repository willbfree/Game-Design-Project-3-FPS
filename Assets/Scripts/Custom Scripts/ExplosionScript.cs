using UnityEngine;
using System.Collections;

public class ExplosionScript : MonoBehaviour
{

    GameObject GM;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GM = GameObject.Find("GameManager");
        StartCoroutine(Disappear());

    }

    void OnCollisionEnter(Collision collisionInfo)
    {
        //Debug.Log (Collisioninfo.impactForceSum.magnitude.ToString());

        if (collisionInfo.gameObject.tag == "enemy") //&& 
                                                     //collisionInfo.impactForceSum.magnitude > targetThresh)
        {
            GameObject enemy = collisionInfo.gameObject;
            WanderingAI ai = enemy.GetComponent<WanderingAI>();
            if (ai != null && ai.IsAlive())
            {
                ai.SetAlive(false);
                if (GM != null) GM.SendMessage("EnemyHit");
                enemy.SendMessage("ReactToHit");
            }

            //GameObject explosion = (GameObject)Instantiate(Explosion);
            //Destroy(gameObject);
        }

        if (collisionInfo.gameObject.GetComponent<IReactiveTarget>() != null)
        {
            IReactiveTarget target = collisionInfo.gameObject.GetComponent<IReactiveTarget>();
            target.ReactToHit();
            //Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {

        
    }

    IEnumerator Disappear()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
