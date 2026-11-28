
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DemoController : MonoBehaviour
{
    
    public Transform hero;          
    public Renderer platform;

    public Transform attacker;
    public Transform defender;

    public Camera cam;
    public Button playButton;

    // cubes
    class Actor
    {
        public Transform root, body;
        public Material mat;
        public Color baseColor;
        public Vector3 startPos;

        public Actor(Transform t)
        {
            root = t;
            body = t.GetChild(0);
            mat = body.GetComponent<Renderer>().material;
            baseColor = mat.color;
            startPos = t.position;
        }

        public void ResetState()
        {
            root.position = startPos;
            root.localScale = Vector3.one;
            body.localRotation = Quaternion.identity;
            body.localPosition = new Vector3(0f, 0.5f, 0f);
            mat.color = baseColor;
        }
    }

    static readonly Color Yellow = new Color(1f, 0.9f, 0.2f);
    static readonly Color Green = new Color(0.3f, 1f, 0.4f);
    static readonly Color Red = new Color(0.9f, 0.2f, 0.2f);

    Actor heroA, atk, def;
    Material platMat;
    Color platBase;
    Vector3 platformTop, camStart;
    Sequence seqA, seqB, timeSeq;
    int done;

    void Start()
    {
        heroA = new Actor(hero);
        atk = new Actor(attacker);
        def = new Actor(defender);

        platMat = platform.material;
        platBase = platMat.color;
        var b = platform.bounds;
        platformTop = new Vector3(b.center.x, b.max.y, b.center.z);
        camStart = cam.transform.position;

        ResetAll();
    }

    void OnDestroy() { KillAll(); Time.timeScale = 1f; }


    public void Play()
    {
        ResetAll();
        playButton.interactable = false;
        done = 0;

        seqA = BuildA();
        seqB = BuildB();
        seqA.OnComplete(OnDone);
        seqB.OnComplete(OnDone);
    }

    public void ResetAll()
    {
        KillAll();
        Time.timeScale = 1f;
        cam.transform.position = camStart;

        heroA.ResetState();
        atk.ResetState();
        def.ResetState();
        platMat.color = platBase;

        playButton.interactable = true;
    }

    void OnDone()
    {
        done++;
        if (done >= 2) playButton.interactable = true;
    }

    void KillAll()
    {
        if (seqA != null && seqA.IsActive()) seqA.Kill();
        if (seqB != null && seqB.IsActive()) seqB.Kill();
        if (timeSeq != null && timeSeq.IsActive()) timeSeq.Kill();
        if (cam != null) cam.transform.DOKill();
    }

    // =================================================================
    //  HELPERS
    // =================================================================
    Tween ColorTo(Material m, Color c, float d)
    {
        return DOTween.To(() => m.color, x => m.color = x, c, d);
    }

    // Color flash: va al color de flaix i torna al base
    Sequence Flash(Material m, Color baseCol, Color flash, float d)
    {
        var s = DOTween.Sequence();
        s.Append(ColorTo(m, flash, d * 0.25f));
        s.Append(ColorTo(m, baseCol, d * 0.75f));
        return s;
    }

    // Time dilation (hit-stop)
    void HitStop()
    {
        if (timeSeq != null && timeSeq.IsActive()) timeSeq.Kill();
        timeSeq = DOTween.Sequence().SetUpdate(true);
        timeSeq.Append(DOTween.To(() => Time.timeScale, v => Time.timeScale = v, 0.1f, 0.05f));
        timeSeq.AppendInterval(0.15f);
        timeSeq.Append(DOTween.To(() => Time.timeScale, v => Time.timeScale = v, 1f, 0.25f));
    }

    void Shake(float strength)
    {
        cam.transform.DOKill(true);
        cam.transform.position = camStart;
        cam.transform.DOShakePosition(0.35f, strength, 25, 90f, false, true);
    }

    Sequence BuildA()
    {
        var s = DOTween.Sequence();

        
        s.Append(heroA.root.DOScale(new Vector3(1.3f, 0.65f, 1.3f), 0.45f));
        s.Join(ColorTo(heroA.mat, Yellow, 0.45f));
        s.Join(Flash(platMat, platBase, Green, 0.9f));
        s.AppendInterval(0.15f);

       
        s.Append(heroA.root.DOScale(new Vector3(0.75f, 1.35f, 0.75f), 0.1f));

        s.Append(heroA.root.DOJump(platformTop, 3f, 1, 1.1f));
        s.Join(heroA.root.DOScale(Vector3.one, 0.6f));
        s.Join(ColorTo(heroA.mat, heroA.baseColor, 0.6f));

       
        s.Append(heroA.root.DOScale(new Vector3(1.35f, 0.6f, 1.35f), 0.1f));
        s.Join(Flash(heroA.mat, heroA.baseColor, Color.white, 0.35f));
        s.Append(heroA.root.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutElastic));

       
        return s;
    }

    Sequence BuildB()
    {
        var s = DOTween.Sequence();
        float contactX = 7.9f;

     
        s.Append(atk.root.DOScale(new Vector3(1.25f, 0.7f, 1.25f), 0.5f));
        s.Join(ColorTo(atk.mat, Yellow, 0.5f));
        s.Join(def.root.DOPunchScale(Vector3.one * 0.2f, 0.5f, 6));

   
        
        s.Append(atk.root.DOMoveX(contactX, 0.25f).SetEase(Ease.InCubic));
        s.Join(atk.root.DOScale(new Vector3(1.5f, 0.75f, 0.75f), 0.25f));
        s.Join(ColorTo(atk.mat, atk.baseColor, 0.25f));

    
  
        s.Append(Flash(def.mat, def.baseColor, Color.white, 0.3f));
        s.Join(def.root.DOScale(new Vector3(0.6f, 1.2f, 1.2f), 0.15f));
        s.Join(atk.root.DOScale(Vector3.one, 0.15f));

    

        s.Append(def.root.DOMoveX(10.9f, 0.6f).SetEase(Ease.OutCubic));
        s.Join(def.root.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutElastic));
        s.Join(def.body.DOLocalRotate(new Vector3(0f, 0f, -360f), 0.6f, RotateMode.FastBeyond360));
        s.Join(def.body.DOLocalMoveY(1.4f, 0.3f).SetLoops(2, LoopType.Yoyo));
        s.Join(atk.root.DOMoveX(7.4f, 0.3f));



        s.Append(def.body.DOShakeRotation(0.6f, new Vector3(0f, 0f, 25f), 20, 90f));
        s.Join(Flash(def.mat, def.baseColor, Red, 0.6f));
        s.Join(atk.root.DOJump(new Vector3(7.4f, 0f, 0f), 1.5f, 2, 0.8f));

   

        s.Append(atk.root.DOMoveX(atk.startPos.x, 0.9f).SetEase(Ease.InOutSine));
        s.Join(def.root.DOMoveX(def.startPos.x, 0.9f).SetEase(Ease.InOutSine));


        return s;
    }
}
