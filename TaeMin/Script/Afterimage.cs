using UnityEngine;

public class Afterimage : MonoBehaviour
{
    public float afterimageDelay;
    private float afterimageDelayTime;

    public GameObject player;

    public float afterimageEndTime;

    public GameObject afterimage;

    public bool makeafterimage;

    private SpriteRenderer spr;
    void Start()
    {
        spr = GetComponent<SpriteRenderer>();
        this.afterimageDelayTime = this.afterimageDelay;
    }

    void FixedUpdate()
    {

        if (this.makeafterimage)
        {
            if (this.afterimageDelayTime <= 0f && Player.instance.isDash == true)
            {
                if (spr.flipX == false)
                {
                    GameObject currentGhost = Instantiate(this.afterimage, this.transform.position, this.transform.rotation);
                    Sprite currentSprite = this.GetComponent<SpriteRenderer>().sprite;
                    currentGhost.transform.localScale = this.transform.localScale;
                    currentGhost.GetComponent<SpriteRenderer>().sprite = currentSprite;
                    this.afterimageDelayTime = this.afterimageDelay;
                    Destroy(currentGhost, afterimageEndTime);
                }
                else
                {
                    GameObject currentGhost = Instantiate(this.afterimage, this.transform.position, this.transform.rotation);
                    Sprite currentSprite = this.GetComponent<SpriteRenderer>().sprite;
                    currentGhost.transform.localScale = this.transform.localScale;
                    currentGhost.GetComponent<SpriteRenderer>().flipX = true;
                    currentGhost.GetComponent<SpriteRenderer>().sprite = currentSprite;
                    this.afterimageDelayTime = this.afterimageDelay;
                    Destroy(currentGhost, afterimageEndTime);
                }
            }
            else
            {
                this.afterimageDelayTime -= Time.deltaTime;
            }
        }
    }
}
