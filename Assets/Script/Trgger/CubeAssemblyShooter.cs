using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CubeAssemblyShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CubeFragment _cubePrefab;
    [SerializeField] private Transform _muzzle;

    [Header("Cube")]
    [SerializeField, Range(2, 3)]
    private int cubesPerSide = 2;

    [SerializeField] private float _cubeSize = 1f;
    [SerializeField] private float _spawnDistance = 0.5f;

    [Header("Sequence")]
    [SerializeField] private float _showTime = 0.15f;
    [SerializeField] private float _splitTime = 0.2f;
    [SerializeField] private float _splitGap = 0.04f;
    [SerializeField] private float _cubeLifetime = 8f;

    [Header("Temporary straight-shot values")]
    [SerializeField] private float _shotSpeed = 20f;

    public bool IsFiring { get; private set; }
    public Transform Muzzle => _muzzle;
    public event Action ShotSequenceCompleted;
    public bool TryStartShot(
        Combatant shooter,
        Vector3 aimDirection,
        float damage,
        Action<CubeFragment,Vector3> launchBehavior = null )
    {
        if(IsFiring)
        {
            return false;
        }

        if (shooter == null || _cubePrefab == null || _muzzle == null)
        {
            Debug.LogError(
                "Combatant、Cube Prefab、Muzzleを設定してください。",
                this);
            return false;
        }
        IsFiring = true;
        StartCoroutine(FireRoutine(shooter, aimDirection.normalized, damage, launchBehavior));
        return true;
    }

    private IEnumerator FireRoutine(
        Combatant shooter,
        Vector3 aimDirection,
        float damage,
        Action<CubeFragment,Vector3> launchBehavior)
    {
        int count = Mathf.Clamp(cubesPerSide, 2, 3);
        int cubeCount = count * count * count;
        float smallCubeSize = _cubeSize / count;
        var root = new GameObject("CubeAssembly");
        root.transform.SetPositionAndRotation(_muzzle.position + _muzzle.forward * _spawnDistance, _muzzle.rotation);
        var cubes = new CubeFragment[cubeCount];
        var splitPositions = new Vector3[cubeCount];
        int index = 0;
        for (int x = 0; x < count; x++)
        {
            for (int y = 0; y < count; y++)
            {
                for (int z = 0; z < count; z++)
                {
                    Vector3 startPosition = new Vector3(
                        (x - (count - 1) * 0.5f) * smallCubeSize,
                        (y - (count - 1) * 0.5f) * smallCubeSize,
                        (z - (count - 1) * 0.5f) * smallCubeSize);
                    CubeFragment cube = Instantiate(_cubePrefab, root.transform);
                    cube.transform.localPosition = startPosition;
                    cube.transform.localRotation = Quaternion.identity;
                    cube.transform.localScale = Vector3.one * smallCubeSize;
                    cube.Initialize(shooter, damage, startPosition);
                    cubes[index] = cube;
                    Debug.Log($"キューブ生成：{index + 1}個目 / 位置：{startPosition}");
                    Vector3 outward = startPosition.sqrMagnitude > 0.0001f ? startPosition.normalized : Vector3.zero;
                    splitPositions[index] = startPosition + outward * _splitGap;
                    index++;
                }
            }
        }
        
        if (_showTime > 0f)
        {
            yield return new WaitForSeconds(_showTime);
        }

        if (_splitTime <= 0f)
        {
            for (int i = 0; i < cubes.Length; i++)
            {
                if (cubes[i] != null)
                {
                    cubes[i].transform.localPosition = splitPositions[i];
                }
            }
        }
        else
        {
            Sequence split = DOTween.Sequence();
            bool hasTween = false;

            for (int i = 0; i < cubes.Length; i++)
            {
                if (cubes[i] == null)
                {
                    continue;
                }

                Tween move = cubes[i].transform
                    .DOLocalMove(splitPositions[i], _splitTime)
                    .SetEase(Ease.OutCubic);

                if (!hasTween)
                {
                    split.Append(move);
                    hasTween = true;
                }
                else
                {
                    split.Join(move);
                }
            }

            if (hasTween)
            {
                yield return split.WaitForCompletion();
            }
        }

        foreach (CubeFragment cube in cubes)
        {
            if (cube == null)
            {
                continue;
            }

            cube.ReleaseFromAssembly(_cubeLifetime);

            if (launchBehavior != null)
            {
                launchBehavior(cube, aimDirection);
            }
            else
            {
                cube.LaunchStraight(aimDirection, _shotSpeed);
            }
        }

        Destroy(root);

        IsFiring = false;
        ShotSequenceCompleted?.Invoke();
    }
}
