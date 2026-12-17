using Godot;
using System.Linq;

public abstract partial class State : Node
{
    public State ParentState { get; private set; }
    public State[] States { get; private set; } = [];

    protected Player Character { get; set; }
    protected Shared SharedData { get; set; }
    protected BodyHsm CurrentHSM { get; set; }

    public sealed override void _Ready()
    {
        SetProcess(false);
        SetPhysicsProcess(false);
        SetProcessInput(false);
        SetProcessUnhandledInput(false);
    }
    
    //cache arrays on startup so the throughput doesnt get big and gassy
    public void Bind(Player character, BodyHsm currentHSM)
    {
        Character = character;
        SharedData = character.SharedData;
        CurrentHSM = currentHSM;
        ParentState = GetParentOrNull<State>();
        States = GetChildren().OfType<State>().ToArray();
        foreach (var state in States) state.Bind(character, currentHSM);
    }

    public virtual void Enter() {}
    public virtual void Exit() {}
    public virtual State CheckTransition() => null;     //returns: target state to transition to or null
    public virtual void Update(double dt) {}            //runs every frame
    public virtual void Animate() {}                    //runs every frame after update
    public virtual State InitialChild() => States[0];   //returns: child state to enter in a composite or States[0]
}