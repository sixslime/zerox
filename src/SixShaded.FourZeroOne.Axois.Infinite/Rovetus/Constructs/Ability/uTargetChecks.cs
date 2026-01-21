namespace SixShaded.FourZeroOne.Axois.Infinite.Rovetus.Constructs.Ability;

public interface uTargetChecks : IConcreteRovetu, uCheckable
{
    public static readonly Rovu<uTargetChecks, Bool> CORRECT_TEAM = new("correct_team");
    public static readonly Rovu<uTargetChecks, Bool> LINE_OF_SIGHT = new("line_of_sight");
    public static readonly Rovu<uTargetChecks, Bool> HIT_AREA = new("hit_area");
    public static readonly Rovu<uTargetChecks, Bool> DEFENSE_TARGET = new("defense_target");
    public static readonly Rovu<uTargetChecks, Bool> ATTACK_TARGET = new("attack_target");
    public static readonly ImplementationStatement<uTargetChecks> __IMPLEMENTS =
        c =>
            c.ImplementGet(
            PASSED,
            iThis =>
                iThis.kRef()
                    .kGetRovi(CORRECT_TEAM)
                    .kAnd(iThis.kRef().kGetRovi(DEFENSE_TARGET))
                    .kAnd(iThis.kRef().kGetRovi(ATTACK_TARGET))
                    .kAnd(iThis.kRef().kGetRovi(LINE_OF_SIGHT))
                    .kAnd(iThis.kRef().kGetRovi(HIT_AREA)));
}