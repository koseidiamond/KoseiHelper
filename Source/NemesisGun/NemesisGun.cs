using Celeste.Mod.CelesteNet;
using Celeste.Mod.CelesteNet.Client;
using Celeste.Mod.CelesteNet.Client.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Celeste.Mod.KoseiHelper.NemesisGun
{
    public class NemesisGun : EverestModule
    {
        public static NemesisGun Instance;

        public NemesisGun()
        {
            Instance = this;
        }

        private bool celesteNetLoaded;

        public static FieldInfo seekerDead;
        public static FieldInfo oshiroStateMachine;
        public static FieldInfo oshiroPreChargeSFX;
        public static FieldInfo oshiroChargeSFX;
        public static FieldInfo dashSwitchPressDirection;
        public static FieldInfo bumperFireMode;
        public static FieldInfo bumperRespawnTimer;
        public static FieldInfo bumperSprite;
        public static FieldInfo bumperSpriteEvil;
        public static FieldInfo bumperLight;
        public static FieldInfo bumperBloom;

        public static MethodInfo seekerGotBouncedOn;
        public static MethodInfo heartGemCollect;
        public static MethodInfo strawberrySeedOnPlayer;
        public static MethodInfo summitGemSmashRoutine;
        public static MethodInfo pufferExplode;
        public static MethodInfo pufferGotoGone;
        public static MethodInfo birdGemCollect;

        private static Vector2 CursorPos => GunInput.CursorPosition;
        private bool GunWasShot => GunInput.GunShot;
        private MTexture gunTexture;
        public static int shotCooldown, recoilCooldown; // todo: registerstaticfield speedruntool iop to prevent savestate bug
        public Level level;
        private static Vector2 lastHeldDirection = Vector2.Zero;
        private static bool isPlayerUnderwater = false;
        private float lastGunRotation = 0f;
        private bool bufferedShot;
        private bool playerUpdateRan; // sob


        private static Vector2 GetEightDirectionalAim(KoseiHelperModuleSettings.NemesisSettings.GunDirections gunDirections)
        {
            Vector2 value = Input.Aim.Value;
            if (isPlayerUnderwater)
            {
                value = lastHeldDirection.SafeNormalize();
            }
            if (value == Vector2.Zero)
            {
                return Vector2.Zero;
            }

            float angle = Calc.Angle(value);
            float angleThreshold = (float)Math.PI / 8f;
            /*if (angle < 0)
            {
                angleThreshold -= Calc.ToRad(5f);
            }*/
            switch (gunDirections)
            {
                case KoseiHelperModuleSettings.NemesisSettings.GunDirections.Horizontal:
                    if (Calc.AbsAngleDiff(angle, 0f) < angleThreshold)
                    {
                        return new Vector2(1f, 0f);
                    }
                    else
                    {
                        return new Vector2(-1f, 0f);
                    }
                case KoseiHelperModuleSettings.NemesisSettings.GunDirections.EightDirections:
                    if (Calc.AbsAngleDiff(angle, 0f) < angleThreshold)
                    {
                        return new Vector2(1f, 0f);
                    }
                    else if (Calc.AbsAngleDiff(angle, (float)Math.PI) < angleThreshold)
                    {
                        return new Vector2(-1f, 0f);
                    }
                    else if (Calc.AbsAngleDiff(angle, -(float)Math.PI / 2f) < angleThreshold)
                    {
                        return new Vector2(0f, -1f);
                    }
                    else if (Calc.AbsAngleDiff(angle, (float)Math.PI / 2f) < angleThreshold)
                    {
                        return new Vector2(0f, 1f);
                    }
                    // Diagonal directions
                    else
                    {
                        if (Calc.AbsAngleDiff(angle, (float)Math.PI / 4) < angleThreshold)
                        {
                            return new Vector2(-1f, -1f);
                        }
                        else if (Calc.AbsAngleDiff(angle, 3 * (float)Math.PI / 4) < angleThreshold)
                        {
                            return new Vector2(1f, -1f);
                        }
                        else if (Calc.AbsAngleDiff(angle, -3 * (float)Math.PI / 4) < angleThreshold)
                        {
                            return new Vector2(1f, 1f);
                        }
                        else if (Calc.AbsAngleDiff(angle, (float)-Math.PI / 4) < angleThreshold)
                        {
                            return new Vector2(-1f, 1f);
                        }
                        else
                        {
                            return new Vector2(Math.Sign(value.X), Math.Sign(value.Y)).SafeNormalize();
                        }
                    }
                default: // Four directions
                    float angleThreshold4D = (float)Math.PI / 4f;
                    if (Calc.AbsAngleDiff(angle, -(float)Math.PI / 2f) <= angleThreshold4D)
                    {
                        return new Vector2(0f, -1f);
                    }
                    else if (Calc.AbsAngleDiff(angle, (float)Math.PI / 2f) <= angleThreshold4D)
                    {
                        return new Vector2(0f, 1f);
                    }
                    else if (Calc.AbsAngleDiff(angle, 0f) < angleThreshold4D)
                    {
                        return new Vector2(1f, 0f);
                    }
                    else if (Calc.AbsAngleDiff(angle, (float)Math.PI) < angleThreshold4D)
                    {
                        return new Vector2(-1f, 0f);
                    }
                    break;
            }
            return Vector2.Zero;
        }


        private static Vector2 GetGunVector(Actor player, Vector2 cursorPos, Facings forceDir)
        {
            float rotation = 3 * MathHelper.Pi / 2;
            Vector2 aim = GetEightDirectionalAim(KoseiHelperModule.Settings.GunSettings.gunDirections);
            if (forceDir == Facings.Right)
                rotation = 0;
            else if (forceDir == Facings.Left)
                rotation = MathHelper.Pi;

            if (aim.X > 0.4)
                rotation = 0;
            if (aim.X < -0.4)
                rotation = MathHelper.Pi;
            if (!(player.OnGround()))
            {
                if (aim.Y > 0.4)
                    rotation = MathHelper.Pi / 2;
            }

            if (aim.Y < -0.4)
                rotation = 3 * MathHelper.Pi / 2;
            if (KoseiHelperModule.Settings.GunSettings.gunDirections == KoseiHelperModuleSettings.NemesisSettings.GunDirections.EightDirections)
            {
                if (Calc.AbsAngleDiff(Calc.Angle(aim), (float)Math.PI / 4) < MathHelper.Pi / 8)
                    rotation = (float)Math.PI / 4 - (float)Math.PI;
                else if (Calc.AbsAngleDiff(Calc.Angle(aim), 3 * (float)Math.PI / 4) < MathHelper.Pi / 8)
                    rotation = 3 * (float)Math.PI / 4 - (float)Math.PI;
                else if (Calc.AbsAngleDiff(Calc.Angle(aim), -3 * (float)Math.PI / 4) < MathHelper.Pi / 8)
                    rotation = -3 * (float)Math.PI / 4 - (float)Math.PI;
                else if (Calc.AbsAngleDiff(Calc.Angle(aim), (float)-Math.PI / 4) < MathHelper.Pi / 8)
                    rotation = (float)-Math.PI / 4 - (float)Math.PI;

            }
            return ToCursor(player, cursorPos).RotateTowards(rotation, MathHelper.TwoPi) * KoseiHelperModule.Settings.GunSettings.SpeedMultiplier * Engine.TimeRate * Engine.TimeRateB;
        }

        public override void LoadContent(bool firstLoad)
        {
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

            Type type = typeof(Seeker);

            seekerDead = type.GetField("dead", flags);
            seekerGotBouncedOn = type.GetMethod("GotBouncedOn", flags);

            type = typeof(AngryOshiro);

            oshiroStateMachine = type.GetField("state", flags);
            oshiroPreChargeSFX = type.GetField("prechargeSfx", flags);
            oshiroChargeSFX = type.GetField("chargeSfx", flags);

            heartGemCollect = typeof(HeartGem).GetMethod("Collect", flags);

            dashSwitchPressDirection = typeof(DashSwitch).GetField("pressDirection", flags);

            strawberrySeedOnPlayer = typeof(StrawberrySeed).GetMethod("OnPlayer", flags);

            type = typeof(Bumper);

            bumperFireMode = type.GetField("fireMode", flags);
            bumperRespawnTimer = type.GetField("respawnTimer", flags);
            bumperSprite = type.GetField("sprite", flags);
            bumperSpriteEvil = type.GetField("spriteEvil", flags);
            bumperLight = type.GetField("light", flags);
            bumperBloom = type.GetField("bloom", flags);

            summitGemSmashRoutine = typeof(SummitGem).GetMethod("SmashRoutine", flags);

            type = typeof(Puffer);
            pufferExplode = type.GetMethod("Explode", flags);
            pufferGotoGone = type.GetMethod("GotoGone", flags);
            gunTexture = GFX.Game[Extensions.gunTexture];
        }

        public override void OnInputInitialize() => GunInput.RegisterInputs();

        public override void OnInputDeregister() => GunInput.DeregisterInputs();

        public override void Load()
        {
            On.Celeste.Player.Update += PlayerUpdated;
            On.Celeste.Player.Render += PlayerRendered;
            On.Monocle.Engine.Update += EngineUpdated;
            Everest.Events.Level.OnLoadLevel += OnLoadLevel;
            if (Everest.Loader.DependencyLoaded(new EverestModuleMetadata { Name = "CelesteNet.Client", Version = new Version(2, 4, 2) }))
            {
                celesteNetLoaded = true;
                RegisterCelesteNet();
            }
        }

        public override void Unload()
        {
            seekerDead = null;
            seekerGotBouncedOn = null;
            oshiroStateMachine = null;
            oshiroPreChargeSFX = null;
            oshiroChargeSFX = null;
            heartGemCollect = null;
            dashSwitchPressDirection = null;
            strawberrySeedOnPlayer = null;
            bumperFireMode = null;
            bumperRespawnTimer = null;
            bumperSprite = null;
            bumperSpriteEvil = null;
            bumperLight = null;
            bumperBloom = null;
            summitGemSmashRoutine = null;
            pufferExplode = null;
            pufferGotoGone = null;
            birdGemCollect = null;

            On.Celeste.Player.Update -= PlayerUpdated;
            On.Celeste.Player.Render -= PlayerRendered;
            On.Monocle.Engine.Update -= EngineUpdated;
            Everest.Events.Level.OnLoadLevel -= OnLoadLevel;

            if (celesteNetLoaded)
            {
                UnregisterCelesteNet();
                celesteNetLoaded = false;
            }
        }

        private void OnLoadLevel(Level level, Player.IntroTypes playerIntro, bool isFromLoader)
        {
            this.level = level;
            bufferedShot = false;
            shotCooldown = 0;
            recoilCooldown = 0;
            GunInput.CursorPosition = new Vector2(1920 / 2, 1080 / 2);
        }

#pragma warning disable CL0004
        private void PlayerUpdated(On.Celeste.Player.orig_Update orig, Player self)
        {
            playerUpdateRan = true;
            Session session = self.SceneAs<Level>().Session;
            isPlayerUnderwater = self.SwimUnderwaterCheck();
            if (self.SwimUnderwaterCheck() && Input.Aim.Value != Vector2.Zero)
            {
                lastHeldDirection = Input.Aim.Value.SafeNormalize();
            }
            if (self.JustRespawned && Extensions.loseGunOnRespawn)
            {
                session.SetFlag("EnableNemesisGun", false);
                KoseiHelperModule.Settings.GunSettings.GunEnabled = false;
            }
            if (session.GetFlag("EnableNemesisGun") || KoseiHelperModule.Settings.GunSettings.GunEnabled)
            {
                GunInput.UpdateInput(self);
                if (shotCooldown > 0)
                    shotCooldown--;
                if (recoilCooldown > 0)
                    recoilCooldown--;
                if (GunWasShot)
                    bufferedShot = true;
                if (Engine.FreezeTimer <= 0f && self.Scene?.TimeActive > 0 && bufferedShot && (TalkComponent.PlayerOver == null || !Input.Talk.Pressed))
                {
                    if (shotCooldown <= 0 &&
                        (self.Dashes > 0 || KoseiHelperModule.Settings.GunSettings.dashBehavior != KoseiHelperModuleSettings.NemesisSettings.DashBehavior.ConsumesDash))
                    {
                        if (self.StateMachine.state != 11 && self.StateMachine.state != 17 &&
                            (self.StateMachine.state != 19 || KoseiHelperModule.Settings.GunSettings.CanShootInFeather))
                        {
                            Vector2 gunVector = GetGunVector(self, CursorPos, self.Facing);

                            Gunshot(self, gunVector);
                            bufferedShot = false;

                            if (celesteNetLoaded)
                                CelesteNetSendGunshot(self, gunVector);
                        }

                        // Non-Interaction recoils (interaction ones are handled in the Bullet class)
                        if (!KoseiHelperModule.Settings.GunSettings.RecoilOnlyOnInteraction && recoilCooldown <= 0
                            && !KoseiHelperModule.Settings.GunSettings.MachineGunMode && self.InControl)
                        {
                            float recoil = KoseiHelperModule.Settings.GunSettings.Recoil * (KoseiHelperModule.Settings.GunSettings.OppositeRecoil ? -1f : 1f);
                            if (GetEightDirectionalAim(KoseiHelperModule.Settings.GunSettings.gunDirections).Y < Math.Sqrt(2) / 2 &&
                            GetEightDirectionalAim(KoseiHelperModule.Settings.GunSettings.gunDirections).Y > -Math.Sqrt(2) / 2 &&
                            !KoseiHelperModule.Settings.GunSettings.RecoilUpwards)
                            {
                                if (self.StateMachine != 1 || (self.StateMachine == 1 && KoseiHelperModule.Settings.GunSettings.RecoilWhileClimbing))
                                    self.Speed.X += recoil * (float)(0 - self.Facing); // Horizontal recoil, by default 80f, same as vanilla backboosts
                            }
                            else if (KoseiHelperModule.Settings.GunSettings.RecoilUpwards)
                                self.Speed.Y -= recoil;
                            // Recoil for all player clones and such (does not work anyways lol)
                            foreach (Entity entity in self.level.Entities)
                            {
                                if (entity is Player extraPlayer && extraPlayer != self)
                                {
                                    if (GetEightDirectionalAim(KoseiHelperModule.Settings.GunSettings.gunDirections).Y < Math.Sqrt(2) / 2 &&
                                    GetEightDirectionalAim(KoseiHelperModule.Settings.GunSettings.gunDirections).Y > -Math.Sqrt(2) / 2 &&
                                    !KoseiHelperModule.Settings.GunSettings.RecoilUpwards)
                                        // Horizontal recoil, by default 80f, same as vanilla backboosts
                                        extraPlayer.Speed.X += recoil * (float)(0 - extraPlayer.Facing);
                                    else if (KoseiHelperModule.Settings.GunSettings.RecoilUpwards)
                                        extraPlayer.Speed.Y -= recoil;
                                }
                            }
                            recoilCooldown = KoseiHelperModule.Settings.GunSettings.RecoilCooldown;
                        }
                        Celeste.Freeze(Engine.DeltaTime * KoseiHelperModule.Settings.GunSettings.FreezeFrames);
                        (self.level).DirectionalShake(GetGunVector(self, CursorPos, self.Facing) / 5);
                        shotCooldown = KoseiHelperModule.Settings.GunSettings.Cooldown;
                        switch (KoseiHelperModule.Settings.GunSettings.dashBehavior)
                        {
                            case KoseiHelperModuleSettings.NemesisSettings.DashBehavior.ConsumesDash:
                                if (self.Dashes > 0)
                                    self.Dashes -= 1;
                                break;
                            case KoseiHelperModuleSettings.NemesisSettings.DashBehavior.None:
                                break;
                            default:
                                Input.Dash.ConsumePress();
                                Input.CrouchDash.ConsumePress();
                                break;
                        }
                    }
                    if (KoseiHelperModule.Settings.GunSettings.dashBehavior == KoseiHelperModuleSettings.NemesisSettings.DashBehavior.ReplacesDash)
                    {
                        Input.Dash.ConsumePress();
                        Input.CrouchDash.ConsumePress();
                    }
                }
            }

            if ((self.JustRespawned || self.IsIntroState) && Extensions.loseGunOnRespawn)
            {
                session.SetFlag("EnableNemesisGun", false);
            }
            orig(self);
        }


        private void EngineUpdated(On.Monocle.Engine.orig_Update orig, Engine self, GameTime gameTime)
        {
            playerUpdateRan = false;
            orig(self, gameTime);
            //copypasted thing so the damn buffer works because the player does NOT UPDATE while the game is frozen
            if (!playerUpdateRan && Engine.FreezeTimer > 0f && level != null && (level.Session.GetFlag("EnableNemesisGun") || KoseiHelperModule.Settings.GunSettings.GunEnabled) && GunWasShot)
                bufferedShot = true;
        }


        private void PlayerRendered(On.Celeste.Player.orig_Render orig, Player self)
        {
            orig(self);
            Session session = self.SceneAs<Level>().Session;
            if (session.GetFlag("EnableNemesisGun") || KoseiHelperModule.Settings.GunSettings.GunEnabled)
            {
                RenderGun(self, self.Facing);
            }
        }

        private void RenderGun(Actor player, Facings facing, Vector2? overrideCursorPos = null)
        {
            gunTexture = GFX.Game[Extensions.gunTexture];
            Vector2 gunVector = Vector2.Zero;
            Level level = player.SceneAs<Level>();
            if (level == null)
                return;
            Player p = player as Player;
            // update rotation only while the player has control
            if (p.StateMachine.state == Player.StIntroRespawn)
            {
                lastGunRotation = facing == Facings.Right ? 0f : MathHelper.Pi;
            }
            else if (!level.Transitioning && level.unpauseTimer <= 0f && !level.Paused)
            {
                if (p.InControl && !p.Dead)
                {
                    gunVector = GetGunVector(player, overrideCursorPos == null ? CursorPos : (Vector2)overrideCursorPos, facing);
                    lastGunRotation = gunVector.ToRotation();
                }
            }
            else
                gunVector = new Vector2((float)Math.Cos(lastGunRotation), (float)Math.Sin(lastGunRotation));
            SpriteEffects effects = gunVector.X < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;

            if (p.StateMachine.state != 15 && (KoseiHelperModule.Settings.GunSettings.CanShootInFeather || p.StateMachine.state != 19))
            {
                // make it invisible if the feather can't use it or if we're in StIntroWakeUp
                gunTexture.DrawCentered(player.Center, Color.White, 1, lastGunRotation, effects);
                if (level.Session.GetFlag("KoseiHelper_NemesisGunDrawOutline"))
                    gunTexture.DrawOutline(player.Center, new Vector2(gunTexture.Width / 2, gunTexture.Height / 2), Color.Black, 1, lastGunRotation, effects);
            }
        }

        private static Vector2 PlayerPosScreenSpace(Actor self)
            => self.Center - (self.Scene as Level).Camera.Position;

        private static Vector2 ToCursor(Actor player, Vector2 cursorPos)
            => Vector2.Normalize((cursorPos / 6) - PlayerPosScreenSpace(player));

        public static void Gunshot(Actor actor, Vector2 velocity)
        {
            if (actor == null || actor.Scene == null)
                return;
            Vector2 actualPlayerPos = actor.Center + new Vector2(-3, -1);
            // This was supposed to support player clones but it breaks some interactions (like dash blocks) :(
            /*foreach (Entity entity in (actor.Scene as Level).Entities)
            {

                if (entity is Player extraPlayer)
                    new Bullet(extraPlayer.Center + new Vector2(-3, -1), GetGunVector(actor, cursorPos, facing), actor);
            }*/
            new Bullet(actualPlayerPos, velocity, actor);
            Audio.Play(Extensions.gunshotSound, actualPlayerPos);
        }

        // CelesteNet compatibility (based on https://github.com/oli-x64/Guneline/blob/master/Guneline.cs)

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RegisterCelesteNet()
        {
            CelesteNetClientContext.OnInit += OnCelesteNetInit;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UnregisterCelesteNet()
        {
            CelesteNetClientContext.OnInit -= OnCelesteNetInit;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CelesteNetSendGunshot(Player player, Vector2 velocity)
        {
            CelesteNetClientModule client = CelesteNetClientModule.Instance;
            if (client?.Context?.Client == null || client.Client.PlayerInfo == null)
                return;
            client.Context.Client.Send(new CelesteNetGunshotData { Player = client.Client.PlayerInfo, Velocity = velocity });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnCelesteNetInit(CelesteNetClientContext ctx)
        {
            if (ctx?.Client == null)
                return;
            ctx.Client.Data.RegisterHandlersIn(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Handle(CelesteNetConnection con, CelesteNetGunshotData gData)
        {
            if (level == null || gData.Player == null || CelesteNetClientModule.Instance?.Client?.PlayerInfo == null ||
                gData.Player.ID == CelesteNetClientModule.Instance.Client.PlayerInfo.ID || level.Paused ||
                !CelesteNetClientModule.Instance.Context.Main.Ghosts.TryGetValue(gData.Player.ID, out Ghost ghost) ||
                (!KoseiHelperModule.Settings.GunSettings.GunEnabled && !level.Session.GetFlag("EnableNemesisGun")))
                return;
            Gunshot(ghost, gData.Velocity);
        }
    }
}