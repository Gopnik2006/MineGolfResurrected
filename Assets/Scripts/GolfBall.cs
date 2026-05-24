using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class GolfBall : MonoBehaviour
{
    [Header("Ball Settings")]
    public float stopThreshold = 0.15f;
    public float drag          = 1.2f;

    [Header("Shot Settings")]
    public float minForce   = 5f;
    public float maxForce   = 22f;
    public float chargeRate = 1.2f;

    [Header("References")]
    public Transform  aimArrow;
    public GameObject powerBarUI;
    public UnityEngine.UI.Slider powerSlider;

    private Vector3   _previousSafePosition;
    private Vector3   _currentSafePosition;
    private Rigidbody _rb;
    private float     _power      = 0f;
    private bool      _charging   = false;
    private bool      _isGrounded = true;
    private MineGrid  _grid;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        MineGrid[] grids = FindObjectsByType<MineGrid>(FindObjectsSortMode.None);

        if (grids.Length > 0)
        {
            _grid = grids[0];
        }
        else
        {
            Debug.LogError("MineGrid not found!");
        }
        _rb.linearDamping  = drag;
        _rb.angularDamping = drag;
        _previousSafePosition = transform.position;
        _currentSafePosition  = transform.position;

        if (aimArrow == null)
        {
            GameObject arrowObj = new GameObject("AimArrow");
            arrowObj.transform.SetParent(transform);
            arrowObj.transform.localPosition = Vector3.zero;
            arrowObj.transform.localRotation = Quaternion.identity;
            aimArrow = arrowObj.transform;
        }
        CreateAimArrow();
    }

    void Start()
    {
        _isGrounded = false;
        Invoke(nameof(SetGrounded), 1f);
    }

    void SetGrounded()
    {
        _isGrounded = true;
    }
    void CreateAimArrow()
    {
        if (aimArrow == null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
        {
            Debug.LogError("Shader not found!");
            return;
        }

        Material arrowMat = new Material(shader);
        arrowMat.color = Color.red;
        arrowMat.EnableKeyword("_EMISSION");
        arrowMat.SetColor("_EmissionColor", Color.red * 2f);

        GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        shaft.transform.SetParent(aimArrow);
        shaft.transform.localPosition = new Vector3(0f, 0f, 1.2f);
        shaft.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        shaft.transform.localScale    = new Vector3(0.08f, 1.2f, 0.08f);
        shaft.GetComponent<MeshRenderer>().material = arrowMat;
        Destroy(shaft.GetComponent<Collider>());

        GameObject tip = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tip.transform.SetParent(aimArrow);
        tip.transform.localPosition = new Vector3(0f, 0f, 2.5f);
        tip.transform.localScale    = new Vector3(0.25f, 0.25f, 0.25f);
        tip.GetComponent<MeshRenderer>().material = arrowMat;
        Destroy(tip.GetComponent<Collider>());

        GameObject base1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        base1.transform.SetParent(aimArrow);
        base1.transform.localPosition = Vector3.zero;
        base1.transform.localScale    = new Vector3(0.15f, 0.15f, 0.15f);
        base1.GetComponent<MeshRenderer>().material = arrowMat;
        Destroy(base1.GetComponent<Collider>());
    }

    void Update()
    {   
        Debug.Log("UPDATE");

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E PRESSED");
        }  
        if (aimArrow != null)
            aimArrow.gameObject.SetActive(_isGrounded);

        if (_isGrounded)
        {
            RotateAimArrow();

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                _charging = true;
                if (powerBarUI) powerBarUI.SetActive(true);
            }

            if (_charging)
            {
                _power = Mathf.Clamp01(_power + Time.deltaTime * chargeRate);
                if (powerSlider) powerSlider.value = _power;
            }

            if (Keyboard.current.eKey.wasReleasedThisFrame && _charging)
            {
                Shoot();
                _charging = false;
                _power    = 0f;
                if (powerBarUI) powerBarUI.SetActive(false);
            }
        }

        if (_isGrounded && !_charging && _rb.linearVelocity.magnitude < stopThreshold)
        {
            _rb.linearVelocity  = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }
    }

    void RotateAimArrow()
    {
        if (aimArrow == null) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 camForward = cam.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();
        aimArrow.forward = camForward;
    }

    void Shoot()
    {
        if (aimArrow == null) return;
        Vector3 dir = aimArrow.forward;
        dir.y = 0f;
        dir.Normalize();

        float force = Mathf.Lerp(minForce, maxForce, _power);
        _rb.WakeUp();
        _rb.linearVelocity  = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _rb.AddForce((dir + Vector3.up * 0.4f) * force, ForceMode.Impulse);
        _isGrounded = false;
        GameManager.Instance.AddStroke();
    }

    
    void OnCollisionEnter(Collision col)
    {
        
        if (col.gameObject.GetComponent<Cell>() != null)
        {
            _isGrounded           = true;
            _previousSafePosition = _currentSafePosition;
            _currentSafePosition  = transform.position;

            Cell landed = GetClosestCell();
            if (landed != null)
                _grid.RevealCell(landed.cx, landed.cy);
        }
    }

    void OnCollisionStay(Collision col)
    {
        if (col.gameObject.GetComponent<Cell>() != null && !_isGrounded)
        {
            _isGrounded = true;
            _currentSafePosition = transform.position;
        }
    }
    
    Cell GetClosestCell()
    {
        Cell best      = null;
        float bestDist = float.MaxValue;
        foreach (Cell c in FindObjectsByType<Cell>(FindObjectsSortMode.None))
        {
            float d = Vector3.Distance(transform.position, c.transform.position);
            if (d < bestDist) { bestDist = d; best = c; }
        }
        return best;
    }

    public void ResetToStart(Vector3 startPos)
    {
        _rb.linearVelocity  = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _rb.WakeUp();
        transform.position = startPos + Vector3.up * 0.5f;
        _isGrounded = true;
        _charging   = false;
        _power      = 0f;
    }

    public void TeleportToPrevious()
    {
        _rb.linearVelocity  = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _rb.WakeUp();
        transform.position = _previousSafePosition + Vector3.up * 1f;
        _isGrounded        = false;
    }

    void OnDrawGizmos()
    {
        if (aimArrow == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, aimArrow.forward * 3f);
    }
}