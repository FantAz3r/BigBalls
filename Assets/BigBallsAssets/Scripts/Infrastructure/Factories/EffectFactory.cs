using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.Factories;
using BigBalls.Infrastructure.DI;
using BigBalls.StaticData;

namespace BigBalls.GameplayObjects
{
    public class EffectFactory : IEffectFactory
    {
        private readonly IObjectResolverProvider _objectResolverProvider;

        private Dictionary<BehaviourType, Func<EffectConfig, int, EffectBehaviour>> _effectToFactory = new();

        public EffectFactory (IObjectResolverProvider objectResolverProvider)
        {
            _objectResolverProvider = objectResolverProvider;

            _effectToFactory = new Dictionary<BehaviourType, Func<EffectConfig, int, EffectBehaviour>>()
            {
                [BehaviourType.Damage] = CreateDamageEffect,
                [BehaviourType.Burn] = CreateFireEffect,
                [BehaviourType.Freeze] = CreateIceEffect,
                [BehaviourType.Explosion] = CreateBomb,
                [BehaviourType.Tunder] = CreateTunder,
                [BehaviourType.ElasticBand] = CreateElasticBand,
                [BehaviourType.EarthShake] = CreateEarthShake,
                [BehaviourType.Laser] = CreateLaser,
                [BehaviourType.Magnet] = CreateMagnet,
                [BehaviourType.Horn] = CreateHorn,
                [BehaviourType.VimpireKnife] = CreateVimpireKnife,
                [BehaviourType.Lava] = CreateLava,
                [BehaviourType.Blizzard] = CreateBlizzard,
                [BehaviourType.Split] = CreateSplite,
                [BehaviourType.Golden] = CreateGolden,
                [BehaviourType.Phantom] = CreatePhantom,
                [BehaviourType.Snow] = CreateSnow,
                [BehaviourType.RustySkates] = CreateSkates,
                [BehaviourType.Boomerang] = CreateBoomerang,
                [BehaviourType.HunterCompass] = CreateHunterCompass,
                [BehaviourType.GlassCannon] = CreateGlassCannons,
                [BehaviourType.LeadBoots] = CreateLeadBoots,
                [BehaviourType.Metronome] = CreateMetronome,
                [BehaviourType.GreedyChest] = CreateGreedyChest,
                [BehaviourType.Poison] = CreatePoison,
            };
        }

        public List<EffectBehaviour> Create (List<EffectConfig> effectConfigs, int level)
        {
            return CreateEffects(effectConfigs, level);
        }

        public List<EffectBehaviour> Create (ArtefactModel artefact)
        {
            return CreateEffects(artefact.ArtefactConfig.Effects, artefact.Level);
        }

        private List<EffectBehaviour> CreateEffects (IEnumerable<EffectConfig> effectConfigs, int level)
        {
            var effectBehaviours = new List<EffectBehaviour>();

            foreach (var effectConfig in effectConfigs)
            {
                EffectBehaviour effectBehaviour = _effectToFactory[effectConfig.Type](effectConfig, level);
                _objectResolverProvider.CurrentResolver.Inject(effectBehaviour);
                effectBehaviours.Add(effectBehaviour);
            }

            return effectBehaviours;
        }

        private EffectBehaviour CreateDamageEffect (EffectConfig config, int level) => new Damage(config as DamageConfig, level);
        private EffectBehaviour CreateFireEffect (EffectConfig config, int level) => new Fire(config as FireConfig, level);
        private EffectBehaviour CreateIceEffect (EffectConfig config, int level) => new Ice(config as IceConfig, level);
        private EffectBehaviour CreateBomb (EffectConfig config, int level) => new Bomb(config as BombConfig, level);
        private EffectBehaviour CreateTunder (EffectConfig config, int level) => new Thunder(config as ThunderConfig, level);
        private EffectBehaviour CreateEarthShake (EffectConfig config, int level) => new EarthShake(config as GroundBallConfig, level);
        private EffectBehaviour CreateLaser (EffectConfig config, int level) => new LineLaser(config as LaserConfig, level);
        private EffectBehaviour CreateLava (EffectConfig config, int level) => new Lava(config as LavaConfig, level);
        private EffectBehaviour CreateBlizzard (EffectConfig config, int level) => new Blizzard(config as BlizzardConfig, level);
        private EffectBehaviour CreateSplite (EffectConfig config, int level) => new Split(config as SplitConfig, level);
        private EffectBehaviour CreateGolden (EffectConfig config, int level) => new Golden(config as GoldenConfig, level);
        private EffectBehaviour CreatePhantom (EffectConfig config, int level) => new Phantom(config as PhantomConfig, level);
        private EffectBehaviour CreatePoison (EffectConfig config, int level) => new Poison(config as PoisonConfig, level);

        private EffectBehaviour CreateSnow (EffectConfig config, int level) => new Snow(config as SnowConfig, level);

        private EffectBehaviour CreateVimpireKnife (EffectConfig config, int level) => new VimpireKnife(config as VimpireKnifeConfig, level);
        private EffectBehaviour CreateElasticBand (EffectConfig config, int level) => new ElasticBand(config as ElasticBandConfig, level);
        private EffectBehaviour CreateHorn (EffectConfig config, int level) => new Horn(config as HornConfig, level);
        private EffectBehaviour CreateMagnet (EffectConfig config, int level) => new Magnet(config as MagnetConfig, level);
        private EffectBehaviour CreateSkates (EffectConfig config, int level) => new RustySkates(config as RustySkatesConfig, level);
        private EffectBehaviour CreateBoomerang (EffectConfig config, int level) => new Boomerang(config as BoomerangConfig, level);
        private EffectBehaviour CreateHunterCompass (EffectConfig config, int level) => new HunterCompass(config as HunterCompassConfig, level);
        private EffectBehaviour CreateGlassCannons (EffectConfig config, int level) => new GlassCannon(config as GlassCannonConfig, level);
        private EffectBehaviour CreateLeadBoots (EffectConfig config, int level) => new LeadBoots(config as LeadBootsConfig, level);
        private EffectBehaviour CreateMetronome (EffectConfig config, int level) => new Metronome(config as MetronomeConfig, level);
        private EffectBehaviour CreateGreedyChest (EffectConfig config, int level) => new GreedyChest(config as GreedyChestConfig, level);
    }
}
