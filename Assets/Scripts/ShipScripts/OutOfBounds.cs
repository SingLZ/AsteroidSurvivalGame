using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    private Rigidbody2D rb;
    private float x;
    private float y;
    private bool isInitialized;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        TryInitializeBounds();
    }

    private void Start()
    {
        TryInitializeBounds();
    }

    private bool TryInitializeBounds()
    {
        if (isInitialized)
        {
            return true;
        }

        if (Camera.main == null)
        {
            return false;
        }

        y = Camera.main.orthographicSize;
        x = Camera.main.aspect * y;

        isInitialized = x > 0f && y > 0f;
        return isInitialized;
    }

    private void Update()
    {
        if (!TryInitializeBounds() || rb == null)
        {
            return;
        }

        if (transform.position.x > x && rb.velocity.x > 0)
        {
            transform.position = new Vector2(-x, transform.position.y);
        }
        else if (transform.position.x < -x && rb.velocity.x < 0)
        {
            transform.position = new Vector2(x, transform.position.y);
        }

        if (transform.position.y > y && rb.velocity.y > 0)
        {
            transform.position = new Vector2(transform.position.x, -y);
        }
        else if (transform.position.y < -y && rb.velocity.y < 0)
        {
            transform.position = new Vector2(transform.position.x, y);
        }
    }

    public float getDistance(Vector3 from, Vector3 to)
    {
        if (!TryInitializeBounds())
        {
            return float.PositiveInfinity;
        }

        Vector3 coords = getCoords(to);
        float magnitude = (x + y) * 2f;

        for (int _x = -1; _x < 2; _x++)
        {
            for (int _y = -1; _y < 2; _y++)
            {
                float distance = Vector3.Distance(from, coords + new Vector3(_x * x * 2f, _y * y * 2f, 0f));
                if (distance < magnitude)
                {
                    magnitude = distance;
                }
            }
        }

        return magnitude;
    }

    public Vector3 getDirection(Vector3 from, Vector3 to)
    {
        if (!TryInitializeBounds())
        {
            return Vector3.zero;
        }

        Vector3 coords = getCoords(to);
        Vector3 result = Vector3.zero;
        float magnitude = (x + y) * 2f;

        for (int _x = -1; _x < 2; _x++)
        {
            for (int _y = -1; _y < 2; _y++)
            {
                Vector3 candidate = coords + new Vector3(_x * x * 2f, _y * y * 2f, 0f);
                float distance = Vector3.Distance(from, candidate);

                if (distance < magnitude)
                {
                    magnitude = distance;
                    result = candidate;
                }
            }
        }

        return from - result;
    }

    public Vector3 getCoords(Vector3 vect)
    {
        if (!TryInitializeBounds() || Mathf.Approximately(x, 0f) || Mathf.Approximately(y, 0f))
        {
            return vect;
        }

        float _x = vect.x;
        float _y = vect.y;

        while (_x > x || _x < -x)
        {
            _x = (_x > x) ? _x - x * 2f : _x + x * 2f;
        }

        while (_y > y || _y < -y)
        {
            _y = (_y > y) ? _y - y * 2f : _y + y * 2f;
        }

        return new Vector2(_x, _y);
    }
}