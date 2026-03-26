using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;

public class CameraController : Singleton<CameraController>
{
    [SerializeField] private Transform _cameraParent;
    [SerializeField] private Transform _cameraHolder;
    [SerializeField] private Camera _camera;
    private Transform _cameraTransform;

    [SerializeField, Range(.0f, 100.0f)] private float distance;
    [SerializeField, Range(1.0f, 20.0f)] private float lerpTime;
    [SerializeField] private Vector2 panLimit;
    [Tooltip("Field of view limit (x: minZoom, y: maxZoom)")]
    [SerializeField] private Vector2 zoomLimit;

    [SerializeField] private InGameEventChannel inGameEventChannel;

    #region Camera Structure

    public Transform cameraParent => _cameraParent;
    public Transform cameraHolder => _cameraHolder;
    public Camera cam => _camera;
    public Transform camTransform => _cameraTransform;

    #endregion

    private bool _isFollowing = true;
    private bool _canZoom = true;

    private Vector3 cameraHolderOffset;

    private Vector3 targetPosition;
    private Vector3 currentPosition;
    private Vector3 dragStartPosition;
    private Vector3 dragCurrentPosition;

    // 1-10 arası olacak
    private float zoom;

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.IslandClickEvent += OnIslandClick;
        inGameEventChannel.UnlockButtonClickEvent += OnUnlockButtonClick;
    }

    private void OnDestroy()
    {
        inGameEventChannel.IslandClickEvent -= OnIslandClick;
        inGameEventChannel.UnlockButtonClickEvent -= OnUnlockButtonClick;
    }

    private void Start()
    {
        BuildStruct();
        cameraHolderOffset = _cameraHolder.localPosition;
        targetPosition = _cameraParent.position;
        zoom = _camera.fieldOfView;
    }

    private void Update()
    {
        HandleTouches();
        HandleMouseClicks();
    }

    void LateUpdate()
    {
        if (_isFollowing)
        {
            _cameraParent.position = Vector3.Lerp(_cameraParent.position, targetPosition, Time.deltaTime * lerpTime);
        }

        if (_canZoom)
        {
            _camera.fieldOfView = Mathf.Lerp(_camera.fieldOfView, zoom, Time.deltaTime * 30f);
        }
    }

    public void LockAndFocus(Vector3 position)
    {
        _isFollowing = false;
        targetPosition = position;

        _cameraParent.DOMove(position, .5f)
            .OnStart(() =>
            {
                enabled = false;
                Vector3 camHolderPos = cameraHolderOffset;
                camHolderPos.y = _cameraHolder.localPosition.y;

                _cameraHolder.DOLocalMove(cameraHolderOffset, .5f);
            })
            .SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                _isFollowing = true;
                targetPosition = position;
            });
    }

    private void OnIslandClick(IslandController island)
    {
        if (!island.isUnlocked)
            return;

        _isFollowing = false;
        targetPosition = island.transform.position;

        _cameraParent.DOMove(island.transform.position, .5f)
            .OnStart(() =>
            {
                Vector3 camHolderPos = cameraHolderOffset;
                camHolderPos.y = _cameraHolder.localPosition.y;

                _cameraHolder.DOLocalMove(cameraHolderOffset, .5f);
            })
            .SetEase(Ease.InQuad)
            .OnComplete(() => 
            {
                _isFollowing = true;
                targetPosition = island.transform.position;
            });
    }

    private void OnUnlockButtonClick(IslandController island)
    {
        _isFollowing = false;
        targetPosition = island.transform.position;

        _cameraParent.DOMove(island.transform.position, .5f)
            .OnStart(() =>
            {
                Vector3 camHolderPos = cameraHolderOffset;
                camHolderPos.y = _cameraHolder.localPosition.y;

                _cameraHolder.DOLocalMove(camHolderPos, .5f);
            })
            .SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                _isFollowing = true;
                targetPosition = island.transform.position;
            });
    }

    private void HandleMouseClicks()
    {
        if (!_isFollowing)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            dragStartPosition = CalculatePlanePosition(Input.mousePosition);
        }

        if (Input.GetMouseButton(0))
        {
            Plane plane = new Plane(Vector3.up, Vector3.zero);

            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (plane.Raycast(ray, out float entry))
            {
                dragCurrentPosition = ray.GetPoint(entry);

                Vector3 pos = _cameraParent.position + dragStartPosition - dragCurrentPosition;

                pos.x = Mathf.Clamp(pos.x, -panLimit.x, panLimit.x);
                pos.z = Mathf.Clamp(pos.z, -panLimit.y, panLimit.y);

                targetPosition = pos;
            }
        }

        zoom -= Input.mouseScrollDelta.y;

        zoom = Mathf.Clamp(zoom, zoomLimit.x, zoomLimit.y);
    }

    private void HandleTouches()
    {
        if (!_isFollowing)
            return;

        if (Input.GetMouseButtonDown(0) && Input.touchCount == 1)
        {
            dragStartPosition = CalculatePlanePosition(Input.mousePosition);
        }

        if (Input.touchCount == 2)
        {
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            Vector2 pinchOrigin = (touchZero.position + touchOne.position) / 2;
            Vector3 pinchOriginPlanePos = CalculatePlanePosition(pinchOrigin);

            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            // performans??
            float previousMagnitude = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float currentMagnitude = (touchZero.position - touchOne.position).magnitude;

            float difference = currentMagnitude - previousMagnitude;

            Zoom(difference, pinchOriginPlanePos);
        }
        else if (Input.GetMouseButton(0))
        {
            Plane plane = new Plane(Vector3.up, Vector3.zero);

            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (plane.Raycast(ray, out float entry))
            {
                dragCurrentPosition = ray.GetPoint(entry);

                Vector3 pos = _cameraParent.position + dragStartPosition - dragCurrentPosition;

                pos.x = Mathf.Clamp(pos.x, -panLimit.x, panLimit.x);
                pos.z = Mathf.Clamp(pos.z, -panLimit.y, panLimit.y);

                targetPosition = pos;
            }
        }

        if (Input.touchCount == 0)
        {
            _isFollowing = true;
        }
    }

    private void Zoom(float amount, Vector3 to)
    {
        Vector3 dir = (to - _camera.transform.position).normalized;

        _cameraHolder.transform.Translate(amount * Time.deltaTime * dir);

        if (_cameraHolder.position.y <= zoomLimit.x)
        {
            _cameraHolder.position = new Vector3(_cameraHolder.position.x, zoomLimit.x, _cameraHolder.position.z);
        }

        if (_cameraHolder.position.y >= zoomLimit.y)
        {
            _cameraHolder.position = new Vector3(_cameraHolder.position.x, zoomLimit.y, _cameraHolder.position.z);
        }
    }

    private Vector3 CalculatePlanePosition(Vector2 screenPoint)
    {
        Vector3 planePos = Vector3.zero;
        Plane plane = new Plane(Vector3.up, Vector3.zero);

        Ray ray = _camera.ScreenPointToRay(screenPoint);

        if (plane.Raycast(ray, out float entry))
        {
            planePos = ray.GetPoint(entry);
        }

        return planePos;
    }

    private void BuildStruct()
    {
        _camera = _camera != null ? _camera : GetComponent<Camera>() ? GetComponent<Camera>() : Camera.main;
        _cameraHolder = _cameraHolder == null ? _camera.transform.parent : _cameraHolder;
        _cameraParent = _cameraParent == null ? _cameraHolder.parent : _cameraParent;
        _cameraTransform = _camera.transform;
    }
}