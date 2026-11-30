using DG.Tweening;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class CamController : MonoBehaviour
{
    public float speed = 1.0f;
    public float rotateUnits = 50f;
    public float rotateTime = 1.2f;
    public GameObject art;
    public GameObject artBack;
    public Material goodSheep;
    public Material badSheep;
    public Material midSheep;
    private bool isReversed = false;
    void Start()
    {
        QualitySettings.vSyncCount = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z + Time.deltaTime * speed);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.position = new Vector3(transform.position.x - Time.deltaTime * speed, transform.position.y, transform.position.z);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z - Time.deltaTime * speed);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.position = new Vector3(transform.position.x + Time.deltaTime * speed, transform.position.y, transform.position.z);
        }
        if (Input.GetKey(KeyCode.Q))
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + Time.deltaTime * speed, transform.position.z);
        }
        if (Input.GetKey(KeyCode.E))
        {
            transform.position = new Vector3(transform.position.x, transform.position.y - Time.deltaTime * speed, transform.position.z);
        }

        if (Input.GetKeyDown(KeyCode.Mouse0) &&
            art.GetComponent<WigglyButton>().pointerOn &&
            art.GetComponent<WigglyButton>().canWiggle)
        {
            Material sheepMat;
            if (isReversed)
            {
                isReversed = false;
                sheepMat = goodSheep;
            }
            else
            {
                isReversed = true;
                sheepMat = badSheep;
            }


            art.transform.DOKill();
            art.transform.localRotation = Quaternion.identity;
            art.GetComponent<WigglyButton>().canWiggle = false;
            Sequence sq = DOTween.Sequence();
            sq.AppendInterval(0.2f);
            sq.Append(art.transform.DOBlendableLocalRotateBy(new Vector3(0, rotateUnits, 0), rotateTime, RotateMode.FastBeyond360).SetRelative(true).SetEase(Ease.OutQuad));
            sq.InsertCallback(rotateTime * 0.3f, () => 
            {
                art.GetComponent<Image>().material = midSheep; 
                artBack.GetComponent<Image>().material = midSheep;
            });
            sq.InsertCallback(rotateTime * 0.7f, () =>
            {
                art.GetComponent<Image>().material = sheepMat; 
                artBack.GetComponent<Image>().material = sheepMat;
            });
            sq.OnComplete(()=>
            {
                art.GetComponent<WigglyButton>().canWiggle = true;
            });
        }

        #if UNITY_STANDALONE_WIN
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
        #endif
    }
}
