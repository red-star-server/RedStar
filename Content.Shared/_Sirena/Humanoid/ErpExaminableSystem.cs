using Content.Shared.CCVar;
using Content.Shared.DetailExaminable;
using Content.Shared.Examine;
using Content.Shared.IdentityManagement;
using Content.Shared.Verbs;
using Robust.Shared.Configuration;
using Robust.Shared.Utility;

namespace Content.Shared._Sirena.Humanoid;

public sealed partial class ErpExaminableSystem : EntitySystem
{
    [Dependency] private ExamineSystemShared _examine = default!;
    [Dependency] private IConfigurationManager _cfg = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<DetailExaminableComponent, GetVerbsEvent<ExamineVerb>>(OnGetExamineVerbs);
    }

    private void OnGetExamineVerbs(Entity<DetailExaminableComponent> ent, ref GetVerbsEvent<ExamineVerb> args)
    {
        if (!_cfg.GetCVar(CCVars.ErpStatus))
            return;

        if (Identity.Name(args.Target, EntityManager) != MetaData(args.Target).EntityName)
            return;

        var detailsRange = _examine.IsInDetailsRange(args.User, ent);
        var user = args.User;

        var verb = new ExamineVerb
        {
            Act = () =>
            {
                var markup = new FormattedMessage();
                var (locId, color) = ent.Comp.ErpStatus switch
                {
                    ErpStatus.Partial => ("humanoid-erp-status-partial", Color.Yellow),
                    ErpStatus.Full    => ("humanoid-erp-status-full",    Color.LimeGreen),
                    _                 => ("humanoid-erp-status-no",      Color.Red)
                };
                markup.PushColor(color);
                markup.AddText(Loc.GetString(locId));
                _examine.SendExamineTooltip(user, ent, markup, false, false);
            },
            Text = Loc.GetString("detail-examinable-erp-verb-text"),
            Category = VerbCategory.Examine,
            Disabled = !detailsRange,
            Message = detailsRange ? null : Loc.GetString("detail-examinable-verb-disabled"),
            Icon = new SpriteSpecifier.Texture(new ResPath("/Textures/_RedStar/Interface/heart.png"))
        };

        args.Verbs.Add(verb);
    }
}
