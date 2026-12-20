using System;
using MyGame.Player;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SeekPlayer", story: "Agent seeks Player at [speed]", category: "Action", id: "5ba3201dc44e0f8a3a5b909250696659")]
public partial class SeekPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<float> Speed;

    private Transform _self;
    private Transform _playerTransform;
    protected override Status OnStart()
    {
        _self = GameObject.transform;
        _playerTransform = PlayerMovement.Instance.transform;
        
        if (_playerTransform == null) return Status.Failure;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_playerTransform == null) return Status.Failure;
        
        Vector3 direction = (_playerTransform.position - _self.position).normalized;
        _self.position += direction * Speed * Time.deltaTime;
        
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

