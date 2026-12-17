using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class BodyHsm : Node
{
    [Export] public Node InitialState;
    [Signal] public delegate void StateChangedEventHandler(string path);

    public State Leaf { get; private set; }

    Shared _sharedData;
    State[] _path = [];                                 //chain from root to leaf
    readonly Dictionary<Type, State> _typeState = [];   //hash table
    readonly List<State> _buffer = new(8);

    //hash lookup for retreiving transition target as an instance of a state class
    public T Get<T>() where T : State => (T)_typeState[typeof(T)];

    public void Init(Player character)
    {
        _sharedData = character.SharedData;
        foreach (var root in GetChildren().OfType<State>())
        {
            root.Bind(character, this);
            PopulateHash(root);
        }
        Transition((State)InitialState);
    }

    void PopulateHash(State stateToAdd)
    {
        _typeState[stateToAdd.GetType()] = stateToAdd;
        GD.Print(stateToAdd);
        foreach (var state in stateToAdd.States) PopulateHash(state);
    }

    public void Update(double dt)
    {
        //TODO: global interrupt on mantle

        //leaf to root
        for (var state = Leaf; state != null; state = state.ParentState)
        {
            if (state.CheckTransition() is State nextState)
            {
                Transition(nextState);
                break;
            }
        }

        //root to leaf update function
        foreach (var state in _path) state.Update(dt);
    }

    //root to leaf animation function
    public void WriteAnimation()
    {
        foreach (var state in _path) state.Animate();
    }

    //repopulate EVERYTHING on state change
    void Transition(State target)
    {
        while (target.States.Length > 0) target = target.InitialChild();
        if (target != Leaf)
        {
            var leastCommonAncestor = CommonAncestor(Leaf, target);

            for (var state = target; state != leastCommonAncestor; state = state.ParentState) _buffer.Add(state);
            for (int i = _buffer.Count - 1; i >= 0; i--) _buffer[i].Enter();

            Leaf = target;
            _buffer.Clear();
            for (var state = Leaf; state != null; state = state.ParentState) _buffer.Add(state);
            _buffer.Reverse();
            _path = [.. _buffer];

            EmitSignal(SignalName.StateChanged, string.Join("/", _path.Select(state => state.Name.ToString())));
        }
    }

    static State CommonAncestor(State a, State b)
    {
        if (a != null && b != null)
        {
            for (var i = a.ParentState; i != null; i = i.ParentState)
            {
                for (var j = b.ParentState; j != null; j = j.ParentState)
                    if (i == j) return i;
            }
        }
        return null;
    }
}
