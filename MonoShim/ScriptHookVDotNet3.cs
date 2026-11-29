using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
    public enum Keys
    {
        None = 0, Back = 8, Tab = 9, Enter = 13, Return = 13, ShiftKey = 16, ControlKey = 17, Menu = 18, Pause = 19,
        Escape = 27, Space = 32, PageUp = 33, PageDown = 34, End = 35, Home = 36, Left = 37, Up = 38, Right = 39, Down = 40,
        Insert = 45, Delete = 46,
        D0 = 48, D1 = 49, D2 = 50, D3 = 51, D4 = 52, D5 = 53, D6 = 54, D7 = 55, D8 = 56, D9 = 57,
        A = 65, B = 66, C = 67, D = 68, E = 69, F = 70, G = 71, H = 72, I = 73, J = 74, K = 75, L = 76, M = 77,
        N = 78, O = 79, P = 80, Q = 81, R = 82, S = 83, T = 84, U = 85, V = 86, W = 87, X = 88, Y = 89, Z = 90,
        NumPad0 = 96, NumPad1 = 97, NumPad2 = 98, NumPad3 = 99, NumPad4 = 100, NumPad5 = 101, NumPad6 = 102, NumPad7 = 103, NumPad8 = 104, NumPad9 = 105,
        F1 = 112, F2 = 113, F3 = 114, F4 = 115, F5 = 116, F6 = 117, F7 = 118, F8 = 119, F9 = 120, F10 = 121, F11 = 122, F12 = 123,
        LShiftKey = 160, RShiftKey = 161, LControlKey = 162, RControlKey = 163
    }
    public class KeyEventArgs : EventArgs { public Keys KeyCode { get; } public KeyEventArgs(Keys k) { KeyCode = k; } }
    public delegate void KeyEventHandler(object sender, KeyEventArgs e);
    public static class Cursor
    {
        [DllImport("user32.dll")] static extern bool GetCursorPos(out System.Drawing.Point lpPoint);
        public static System.Drawing.Point Position { get { GetCursorPos(out var p); return p; } }
    }
}

namespace System.Drawing { public struct Point { public int X; public int Y; } }

namespace GTA.Math
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Vector3
    {
        public float X, Y, Z;
        public Vector3(float x, float y, float z) { X = x; Y = y; Z = z; }
        public float Length() => (float)System.Math.Sqrt(X * X + Y * Y + Z * Z);
        public float DistanceTo(Vector3 o) => (this - o).Length();
        public static Vector3 Zero => new Vector3(0f, 0f, 0f);
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vector3 operator *(Vector3 a, float d) => new Vector3(a.X * d, a.Y * d, a.Z * d);
        public static Vector3 operator /(Vector3 a, float d) => new Vector3(a.X / d, a.Y / d, a.Z / d);
    }
}

namespace GTA.Native
{
    public enum Hash : ulong
    {
        PLAYER_PED_ID = 0xD80958FC74E988A6, IS_PED_IN_ANY_VEHICLE = 0x997ABD671D25CA0B,
        GET_VEHICLE_PED_IS_IN = 0x9A9112A0FE9A4713, DOES_ENTITY_EXIST = 0x7239B21A38F536BA,
        GET_ENTITY_MODEL = 0x9F47B058362C84B5, GET_VEHICLE_CLASS = 0x29439776AAA00A62,
        GET_DISPLAY_NAME_FROM_VEHICLE_MODEL = 0xB215AAC32D25D019, SET_VEHICLE_ON_GROUND_PROPERLY = 0x49733E92263139D1,
        IS_CONTROL_JUST_PRESSED = 0x580417101DDB492F, IS_CONTROL_PRESSED = 0xF3A21BCD95725A4A,
        DISABLE_CONTROL_ACTION = 0xFE99B66D079CF6BC, SET_MOUSE_CURSOR_THIS_FRAME = 0xAAE7CE1D63167423,
        GET_GAME_TIMER = 0x9CD27B0045628463, DRAW_RECT = 0x3A618A217E5154F0,
        BEGIN_TEXT_COMMAND_DISPLAY_TEXT = 0x25FBB336DF1804CB, SET_TEXT_FONT = 0x66E0276CC5F6B9DA,
        SET_TEXT_SCALE = 0x07C837F9A01C34C9, SET_TEXT_COLOUR = 0xBE6B23FFA53FB442,
        SET_TEXT_CENTRE = 0xC02F4DBFB51D988B, ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME = 0x6C188BE134E074AA,
        END_TEXT_COMMAND_DISPLAY_TEXT = 0xCD015E5BB0D96A57, BEGIN_TEXT_COMMAND_THEFEED_POST = 0x202709F4C58A0424,
        END_TEXT_COMMAND_THEFEED_POST_TICKER = 0x2ED7843F8F801023, BEGIN_TEXT_COMMAND_PRINT = 0xB87A37EEB7FAA67D,
        END_TEXT_COMMAND_PRINT = 0x9D77056A530643F6,
        BEGIN_TEXT_COMMAND_GET_SCREEN_WIDTH_OF_DISPLAY_TEXT = 0x54CE8AC98E120CAB,
        END_TEXT_COMMAND_GET_SCREEN_WIDTH_OF_DISPLAY_TEXT = 0x85F061DA64ED2F67,
        SET_VEHICLE_TYRES_CAN_BURST = 0xEB9DC3C7D8596C46, GET_VEHICLE_TYRES_CAN_BURST = 0x678B9BB8C3F05FEB,
        SET_VEHICLE_WHEELS_CAN_BREAK = 0x29B18B4FD460CA8F, SET_VEHICLE_CAN_BE_VISIBLY_DAMAGED = 0x4C7028DBE24A0345,
        SET_VEHICLE_ENGINE_CAN_DEGRADE = 0x983765856F2564F9, SET_VEHICLE_STRONG = 0x3E8C8727991A8A0B,
        SET_ENTITY_PROOFS = 0xFAEE099C6F890BB8, GET_ENTITY_HEALTH = 0xEEF059FAD016D209,
        SET_ENTITY_HEALTH = 0x6B76DC1F3AE6E6A3, GET_ENTITY_SPEED = 0xD5037BA82E12416F,
        SET_VEHICLE_FIXED = 0x115722B1B9C14C1C, GET_VEHICLE_ENGINE_HEALTH = 0xC45D23BAF168AAB8,
        SET_VEHICLE_ENGINE_HEALTH = 0x45F6D8EEF34ABEF1, GET_VEHICLE_BODY_HEALTH = 0xF271147EB7B40F12,
        SET_VEHICLE_BODY_HEALTH = 0xB77D05AC8C78AADB, PLAY_SOUND_FRONTEND = 0x67C540AA08E4A6F5
    }

    public class InputArgument
    {
        private static readonly IntPtr[] _ring = InitRing();
        private static int _idx = 0;
        private static IntPtr[] InitRing()
        {
            var a = (IntPtr[])Array.CreateInstance(typeof(IntPtr), 64);
            for (int i = 0; i < 64; i++) a[i] = Marshal.AllocHGlobal(256);
            return a;
        }
        public ulong Value { get; }
        public InputArgument(ulong val) { Value = val; }
        public InputArgument(int val) { Value = (ulong)val; }
        public InputArgument(uint val) { Value = val; }
        public InputArgument(bool val) { Value = val ? 1UL : 0UL; }
        public unsafe InputArgument(float val) { Value = *(uint*)&val; }
        public unsafe InputArgument(string val)
        {
            IntPtr b = _ring[_idx]; _idx = (_idx + 1) & 63;
            byte[] bytes = System.Text.Encoding.ASCII.GetBytes(val ?? "");
            int len = System.Math.Min(bytes.Length, 254);
            Marshal.Copy(bytes, 0, b, len); ((byte*)b)[len] = 0;
            Value = (ulong)b;
        }
        public static implicit operator InputArgument(int v) => new InputArgument(v);
        public static implicit operator InputArgument(uint v) => new InputArgument(v);
        public static implicit operator InputArgument(ulong v) => new InputArgument(v);
        public static implicit operator InputArgument(float v) => new InputArgument(v);
        public static implicit operator InputArgument(bool v) => new InputArgument(v);
        public static implicit operator InputArgument(string v) => new InputArgument(v);
    }
    public static unsafe class Function
    {
        public static void Call(Hash hash, params InputArgument[] args) => Call((ulong)hash, args);
        public static void Call(ulong hash, params InputArgument[] args)
        {
            GTA.MonoBridgeHost.BridgeNativeInit(hash);
            for (int i = 0; i < args.Length; i++) GTA.MonoBridgeHost.BridgeNativePush64(args[i].Value);
            GTA.MonoBridgeHost.BridgeNativeCall();
        }
        public static T Call<T>(Hash hash, params InputArgument[] args) => Call<T>((ulong)hash, args);
        public static T Call<T>(ulong hash, params InputArgument[] args)
        {
            GTA.MonoBridgeHost.BridgeNativeInit(hash);
            for (int i = 0; i < args.Length; i++) GTA.MonoBridgeHost.BridgeNativePush64(args[i].Value);
            ulong res = GTA.MonoBridgeHost.BridgeNativeCall();
            if (typeof(T) == typeof(int)) return (T)(object)(int)res;
            if (typeof(T) == typeof(bool)) return (T)(object)(res != 0);
            if (typeof(T) == typeof(float)) { float f = *(float*)&res; return (T)(object)f; }
            if (typeof(T) == typeof(string)) return (T)(object)(Marshal.PtrToStringAnsi((IntPtr)res) ?? "");
            return default(T);
        }
    }
}

namespace GTA.UI
{
    using GTA.Native;
    public static class Notification
    {
        public static void PostTicker(string msg, bool imp, bool cache = true)
        {
            Function.Call(Hash.BEGIN_TEXT_COMMAND_THEFEED_POST, "STRING");
            Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, msg);
            Function.Call(Hash.END_TEXT_COMMAND_THEFEED_POST_TICKER, imp, cache);
        }
        public static void Show(string msg, bool blinking = false) => PostTicker(msg, blinking);
    }
    public static class Screen
    {
        public static void ShowSubtitle(string msg, int dur = 2500)
        {
            Function.Call(Hash.BEGIN_TEXT_COMMAND_PRINT, "STRING");
            Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, msg);
            Function.Call(Hash.END_TEXT_COMMAND_PRINT, dur, true);
        }
    }
}

namespace GTA
{
    using GTA.Math;
    using GTA.Native;
    using System.Windows.Forms;

    public enum Control { Attack = 24, Attack2 = 257, Aim = 25, LookLeftRight = 1, LookUpDown = 2, FrontendUp = 172, FrontendDown = 173, FrontendLeft = 174, FrontendRight = 175, FrontendAccept = 201, FrontendCancel = 202, FrontendX = 203, FrontendY = 204, FrontendLb = 205, FrontendRb = 206, CursorAccept = 237 }
    public enum VehicleClass { Compacts = 0, Sedans = 1, SUVs = 2, Coupes = 3, Muscle = 4, SportsClassics = 5, Sports = 6, Super = 7, Motorcycles = 8, OffRoad = 9, Industrial = 10, Utility = 11, Vans = 12, Cycles = 13, Boats = 14, Helicopters = 15, Planes = 16, Service = 17, Emergency = 18, Military = 19, Commercial = 20, Trains = 21 }
    public enum VehicleColor { MetallicBlack = 0, MetallicGraphiteBlack = 1, MetallicBlackSteel = 2, MetallicDarkSilver = 3, MetallicSilver = 4, MetallicBlueSilver = 5, MetallicSteelGray = 6, MetallicShadowSilver = 7, MetallicStoneSilver = 8, MetallicMidnightSilver = 9, MetallicGunMetal = 10, MetallicAnthraciteGray = 11, MatteBlack = 12, MatteGray = 13, MatteLightGray = 14, UtilBlack = 15, UtilBlackPoly = 16, UtilDarkSilver = 17, UtilSilver = 18, UtilGunMetal = 19, UtilShadowSilver = 20, WornBlack = 21, WornGraphite = 22, WornSilverGray = 23, WornSilver = 24, WornBlueSilver = 25, WornShadowSilver = 26, MetallicRed = 27, MetallicTorinoRed = 28, MetallicFormulaRed = 29, MetallicBlazeRed = 30, MetallicGracefulRed = 31, MetallicGarnetRed = 32, MetallicDesertRed = 33, MetallicCabernetRed = 34, MetallicCandyRed = 35, MetallicSunriseOrange = 36, MetallicClassicGold = 37, MetallicOrange = 38, MatteRed = 39, MatteDarkRed = 40, MatteOrange = 41, MatteYellow = 42, UtilRed = 43, UtilBrightRed = 44, UtilGarnetRed = 45, WornRed = 46, WornGoldenRed = 47, WornDarkRed = 48, MetallicDarkGreen = 49, MetallicRacingGreen = 50, MetallicSeaGreen = 51, MetallicOliveGreen = 52, MetallicGreen = 53, MetallicGasolineBlueGreen = 54, MatteLimeGreen = 55, UtilDarkGreen = 56, UtilGreen = 57, WornDarkGreen = 58, WornGreen = 59, WornSeaWash = 60, MetallicMidnightBlue = 61, MetallicDarkBlue = 62, MetallicSaxonyBlue = 63, MetallicBlue = 64, MetallicMarinerBlue = 65, MetallicHarborBlue = 66, MetallicDiamondBlue = 67, MetallicSurfBlue = 68, MetallicNauticalBlue = 69, MetallicBrightBlue = 70, MetallicPurpleBlue = 71, MetallicSpinnakerBlue = 72, MetallicUltraBlue = 73, UtilDarkBlue = 75, UtilMidnightBlue = 76, UtilBlue = 77, UtilSeaFoamBlue = 78, UtilLightningBlue = 79, UtilMauiBluePoly = 80, UtilBrightBlue = 81, MatteDarkBlue = 82, MatteBlue = 83, MatteMidnightBlue = 84, WornDarkBlue = 85, WornBlue = 86, WornLightBlue = 87, MetallicTaxiYellow = 88, MetallicRaceYellow = 89, MetallicBronze = 90, MetallicYellowBird = 91, MetallicLime = 92, MetallicChampagne = 93, MetallicPuebloBeige = 94, MetallicDarkIvory = 95, MetallicChocoBrown = 96, MetallicGoldenBrown = 97, MetallicLightBrown = 98, MetallicStrawBeige = 99, MetallicMossBrown = 100, MetallicBistonBrown = 101, MetallicBeechwood = 102, MetallicDarkBeechwood = 103, MetallicChocoOrange = 104, MetallicBeachSand = 105, MetallicSunBleechedSand = 106, MetallicCream = 107, UtilBrown = 108, UtilMediumBrown = 109, UtilLightBrown = 110, MetallicWhite = 111, MetallicFrostWhite = 112, WornHoneyBeige = 113, WornBrown = 114, WornDarkBrown = 115, WornStrawBeige = 116, BrushedSteel = 117, BrushedBlackSteel = 118, BrushedAluminium = 119, Chrome = 120, WornOffWhite = 121, UtilOffWhite = 122, WornOrange = 123, WornLightOrange = 124, MetallicSecuricorGreen = 125, WornTaxiYellow = 126, PoliceCarBlue = 127, MatteGreen = 128, MatteBrown = 129, MatteWhite = 131, WornWhite = 132, WornOliveArmyGreen = 133, PureWhite = 134, HotPink = 135, Salmonpink = 136, MetallicVermillionPink = 137, Orange = 138, Green = 139, Blue = 140, MettalicBlackBlue = 141, MetallicBlackPurple = 142, MetallicBlackRed = 143, HunterGreen = 144, MetallicPurple = 145, MetaillicVDarkBlue = 146, ModshopBlack1 = 147, MattePurple = 148, MatteDarkPurple = 149, MetallicLavaRed = 150, MatteForestGreen = 151, MatteOliveDrab = 152, MatteDesertBrown = 153, MatteDesertTan = 154, MatteFoliageGreen = 155, DefaultAlloyColor = 156, EpsilonBlue = 157, PureGold = 158, BrushedGold = 159 }
    public enum VehicleWheelType { Sport = 0, Muscle = 1, Lowrider = 2, SUV = 3, Offroad = 4, Tuner = 5, BikeWheels = 6, HighEnd = 7, BennysOriginals = 8, BennysBespoke = 9, OpenWheel = 10, Street = 11, Track = 12 }
    public enum VehicleModType { Spoilers = 0, FrontBumper = 1, RearBumper = 2, SideSkirt = 3, Exhaust = 4, Frame = 5, Grille = 6, Hood = 7, Fender = 8, RightFender = 9, Roof = 10, Engine = 11, Brakes = 12, Transmission = 13, Horns = 14, Suspension = 15, Armor = 16, FrontWheel = 23, RearWheel = 24, PlateHolders = 25, VanityPlates = 26, TrimDesign = 27, Ornaments = 28, Dashboard = 29, DialDesign = 30, DoorSpeakers = 31, Seats = 32, SteeringWheels = 33, ColumnShifterLevers = 34, Plaques = 35, Speakers = 36, Trunk = 37, Hydraulics = 38, EngineBlock = 39, AirFilter = 40, Struts = 41, ArchCover = 42, Aerials = 43, Trim = 44, Tank = 45, Windows = 46, Livery = 48 }
    public enum BlipSprite { Standard = 1, PersonalVehicleCar = 225, Garage = 357, Bennys = 446 }
    public enum BlipColor { White = 0, Red = 1, Green = 2, Blue = 3, Yellow = 5, Purple = 7 }
    public struct Model
    {
        public int Hash { get; }
        public Model(int hash) { Hash = hash; }
        public Model(string name) { Hash = Game.GenerateHash(name); }
        public static implicit operator Model(int h) => new Model(h);
        public static implicit operator Model(string n) => new Model(n);
    }

    public class Camera
    {
        public int Handle { get; }
        public Camera(int handle) { Handle = handle; }
        public Vector3 Position { get; set; }
        public Vector3 Rotation { get; set; }
        public float FieldOfView { get; set; } = 50f;
        public bool IsActive { get; set; }
        public bool Exists() => Handle != 0;
        public void Delete() { }
        public void PointAt(Vector3 target) { }
    }

    public class Blip
    {
        public int Handle { get; }
        public Blip(int handle) { Handle = handle; }
        public Vector3 Position { get; set; }
        public BlipSprite Sprite { get; set; }
        public BlipColor Color { get; set; }
        public string Name { get; set; } = "";
        public bool IsShortRange { get; set; }
        public float Scale { get; set; } = 1f;
        public bool Exists() => Handle != 0;
        public void Delete() { }
    }

    public static class Audio
    {
        public static void PlaySoundFrontend(string soundName, string setName) => Function.Call(Hash.PLAY_SOUND_FRONTEND, -1, soundName, setName, true);
    }
        public unsafe class HandlingData
    {
        private readonly IntPtr _ptr;
        public HandlingData(IntPtr ptr) { _ptr = ptr; }
        public bool IsValid => (ulong)_ptr > 0x10000 && (ulong)_ptr < 0x7FFFFFFFFFFF;
        private float R(int o) => IsValid ? *(float*)(_ptr + o) : 0f;
        private void W(int o, float v) { if (IsValid && !float.IsNaN(v) && !float.IsInfinity(v)) *(float*)(_ptr + o) = v; }
        public float Mass { get => R(0x0C); set => W(0x0C, value); }
        public Vector3 InertiaMultiplier { get => new Vector3(R(0x30), R(0x34), R(0x38)); set { W(0x30, value.X); W(0x34, value.Y); W(0x38, value.Z); } }
        public float CollisionDamageMultiplier { get => R(0xF0); set => W(0xF0, value); }
        public float WeaponDamageMultiplier { get => R(0xF4); set => W(0xF4, value); }
        public float DeformationDamageMultiplier { get => R(0xF8); set => W(0xF8, value); }
        public float EngineDamageMultiplier { get => R(0xFC); set => W(0xFC, value); }
        public float SuspensionForce { get => R(0xBC); set => W(0xBC, value); }
        public float SuspensionCompressionDamping { get => R(0xC0); set => W(0xC0, value); }
        public float SuspensionReboundDamping { get => R(0xC4); set => W(0xC4, value); }
        public float SuspensionUpperLimit { get => R(0xC8); set => W(0xC8, value); }
        public float SuspensionLowerLimit { get => R(0xCC); set => W(0xCC, value); }
        public float SuspensionRaise { get => R(0xD0); set => W(0xD0, value); }
        public float AntiRollBarForce { get => R(0xDC); set => W(0xDC, value); }
        public float RollCenterHeightFront { get => R(0xE8); set => W(0xE8, value); }
        public float RollCenterHeightRear { get => R(0xEC); set => W(0xEC, value); }
    }

    public unsafe class Vehicle
    {
        private bool _canTiresBurst = true;
        private bool _canWheelsBreak = true;
        private bool _canBeVisiblyDamaged = true;
        private bool _canEngineDegrade = true;
        private bool _isAxlesStrong = false;
        private bool _isFireProof = false;
        private bool _isExplosionProof = false;

        public int Handle { get; }
        public Vehicle(int handle) { Handle = handle; }
        public bool Exists() => Handle != 0 && Function.Call<bool>(Hash.DOES_ENTITY_EXIST, Handle);
        public Model Model => new Model(Function.Call<int>(Hash.GET_ENTITY_MODEL, Handle));
        public VehicleClass ClassType => (VehicleClass)Function.Call<int>(Hash.GET_VEHICLE_CLASS, Handle);
        public string DisplayName => Function.Call<string>(Hash.GET_DISPLAY_NAME_FROM_VEHICLE_MODEL, Model.Hash);
        public float Speed => Function.Call<float>(Hash.GET_ENTITY_SPEED, Handle);
        public int Health { get => Function.Call<int>(Hash.GET_ENTITY_HEALTH, Handle); set => Function.Call(Hash.SET_ENTITY_HEALTH, Handle, value, 0); }
        public float EngineHealth { get => Function.Call<float>(Hash.GET_VEHICLE_ENGINE_HEALTH, Handle); set => Function.Call(Hash.SET_VEHICLE_ENGINE_HEALTH, Handle, value); }
        public float BodyHealth { get => Function.Call<float>(Hash.GET_VEHICLE_BODY_HEALTH, Handle); set => Function.Call(Hash.SET_VEHICLE_BODY_HEALTH, Handle, value); }
        public void Repair() => Function.Call(Hash.SET_VEHICLE_FIXED, Handle);
        public void PlaceOnGround() => Function.Call(Hash.SET_VEHICLE_ON_GROUND_PROPERLY, Handle);
        public bool CanTiresBurst { get => _canTiresBurst; set { _canTiresBurst = value; Function.Call(Hash.SET_VEHICLE_TYRES_CAN_BURST, Handle, value); } }
        public bool CanWheelsBreak { get => _canWheelsBreak; set { _canWheelsBreak = value; Function.Call(Hash.SET_VEHICLE_WHEELS_CAN_BREAK, Handle, value); } }
        public bool CanBeVisiblyDamaged { get => _canBeVisiblyDamaged; set { _canBeVisiblyDamaged = value; Function.Call(Hash.SET_VEHICLE_CAN_BE_VISIBLY_DAMAGED, Handle, value); } }
        public bool CanEngineDegrade { get => _canEngineDegrade; set { _canEngineDegrade = value; Function.Call(Hash.SET_VEHICLE_ENGINE_CAN_DEGRADE, Handle, value); } }
        public bool IsAxlesStrong { get => _isAxlesStrong; set { _isAxlesStrong = value; Function.Call(Hash.SET_VEHICLE_STRONG, Handle, value); } }
        public bool IsFireProof { get => _isFireProof; set { _isFireProof = value; Function.Call(Hash.SET_ENTITY_PROOFS, Handle, false, _isFireProof, _isExplosionProof, false, false, false, false, false); } }
        public bool IsExplosionProof { get => _isExplosionProof; set { _isExplosionProof = value; Function.Call(Hash.SET_ENTITY_PROOFS, Handle, false, _isFireProof, _isExplosionProof, false, false, false, false, false); } }
        public HandlingData HandlingData
        {
            get
            {
                IntPtr a = MonoBridgeHost.BridgeGetEntityAddr(Handle);
                if ((ulong)a < 0x10000) return new HandlingData(IntPtr.Zero);
                IntPtr p = *(IntPtr*)(a + 0x960);
                if ((ulong)p < 0x10000 || (ulong)p > 0x7FFFFFFFFFFF) p = *(IntPtr*)(a + 0x938);
                return new HandlingData(p);
            }
        }
    }

    public class Ped
    {
        public int Handle { get; }
        public Ped(int handle) { Handle = handle; }
        public bool Exists() => Handle != 0 && Function.Call<bool>(Hash.DOES_ENTITY_EXIST, Handle);
        public bool IsInVehicle() => Function.Call<bool>(Hash.IS_PED_IN_ANY_VEHICLE, Handle, false);
        public Vehicle CurrentVehicle => IsInVehicle() ? new Vehicle(Function.Call<int>(Hash.GET_VEHICLE_PED_IS_IN, Handle, false)) : new Vehicle(0);
    }

    public class Player { public Ped Character => new Ped(Function.Call<int>(Hash.PLAYER_PED_ID)); }

    public static class Game
    {
        public static Player Player { get; } = new Player();
        public static int GameTime => Function.Call<int>(Hash.GET_GAME_TIMER);
        public static bool IsControlJustPressed(Control c) => Function.Call<bool>(Hash.IS_CONTROL_JUST_PRESSED, 0, (int)c);
        public static bool IsControlPressed(Control c) => Function.Call<bool>(Hash.IS_CONTROL_PRESSED, 0, (int)c);
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vKey);
        public static bool IsKeyPressed(Keys k) => (GetAsyncKeyState((int)k) & 0x8000) != 0;
        public static int GenerateHash(string input)
        {
            if (string.IsNullOrEmpty(input)) return 0;
            uint hash = 0;
            string lower = input.ToLowerInvariant();
            for (int i = 0; i < lower.Length; i++)
            {
                hash += (byte)lower[i];
                hash += (hash << 10);
                hash ^= (hash >> 6);
            }
            hash += (hash << 3);
            hash ^= (hash >> 11);
            hash += (hash << 15);
            return (int)hash;
        }
    }

    public static class World
    {
        public static Blip CreateBlip(Vector3 position) => new Blip(1) { Position = position };
        public static Vehicle[] GetAllVehicles()
        {
            int[] buf = (int[])Array.CreateInstance(typeof(int), 256);
            int count = MonoBridgeHost.BridgeGetAllVeh(buf, 256);
            if (count <= 0) return (Vehicle[])Array.CreateInstance(typeof(Vehicle), 0);
            Vehicle[] l = (Vehicle[])Array.CreateInstance(typeof(Vehicle), count);
            for (int i = 0; i < count; i++) l[i] = new Vehicle(buf[i]);
            return l;
        }
    }
        public class ScriptSettings
    {
        private readonly string _path;
        public ScriptSettings(string path) { _path = path; }
        public static ScriptSettings Load(string path) => new ScriptSettings(path);
        public T GetValue<T>(string section, string name, T defaultValue)
        {
            try
            {
                if (!File.Exists(_path)) return defaultValue;
                bool inSec = false;
                foreach (var raw in File.ReadAllLines(_path))
                {
                    string line = raw.Trim();
                    if (line.StartsWith("[") && line.EndsWith("]"))
                        inSec = line.Substring(1, line.Length - 2).Equals(section, StringComparison.OrdinalIgnoreCase);
                    else if (inSec && line.Contains("="))
                    {
                        var sep = (char[])Array.CreateInstance(typeof(char), 1);
                        sep.SetValue('=', 0);
                        var kv = line.Split(sep, 2);
                        string k = (string)kv.GetValue(0);
                        string v = (string)kv.GetValue(1);
                        if (k.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                            return (T)Convert.ChangeType(v.Trim(), typeof(T));
                    }
                }
            }
            catch { }
            return defaultValue;
        }
        public void SetValue<T>(string section, string name, T value) { }
        public void Save() { }
    }

    public abstract class Script
    {
        private ScriptSettings _settings;
        public string Filename { get; set; } = "";
        public string BaseDirectory => Path.Combine(Directory.GetCurrentDirectory(), "scripts");
        public ScriptSettings Settings => _settings ?? (_settings = ScriptSettings.Load(Path.ChangeExtension(Filename, ".ini")));
        public int Interval { get; set; } = 0;
        public event EventHandler Tick;
        public event EventHandler Aborted;
        public event System.Windows.Forms.KeyEventHandler KeyDown;
        public event System.Windows.Forms.KeyEventHandler KeyUp;
        public void OnTickInternal() { Tick?.Invoke(this, EventArgs.Empty); }
        public void Abort() { Aborted?.Invoke(this, EventArgs.Empty); }
        protected void Wait(int ms) { }
    }

    public static class MonoBridgeHost
    {
        private static readonly List<Script> _scripts = new List<Script>();
        private static bool _loaded = false;

        [DllImport("MiniDotNet.asi", CallingConvention = CallingConvention.Cdecl)] public static extern void BridgeNativeInit(ulong hash);
        [DllImport("MiniDotNet.asi", CallingConvention = CallingConvention.Cdecl)] public static extern void BridgeNativePush64(ulong val);
        [DllImport("MiniDotNet.asi", CallingConvention = CallingConvention.Cdecl)] public static extern ulong BridgeNativeCall();
        [DllImport("MiniDotNet.asi", CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr BridgeGetEntityAddr(int handle);
        [DllImport("MiniDotNet.asi", CallingConvention = CallingConvention.Cdecl)] public static extern int BridgeGetAllVeh(int[] arr, int arrSize);

        public static void InitializeAll()
        {
            if (_loaded) return;
            _loaded = true;
            Log("=== Mono Bridge Starting ===");

            try
            {
                string scriptsDir = Path.Combine(Directory.GetCurrentDirectory(), "scripts");
                if (!Directory.Exists(scriptsDir)) return;

                foreach (string dll in Directory.GetFiles(scriptsDir, "*.dll"))
                {
                    string name = Path.GetFileName(dll);
                    if (name.Equals("MiniDotNet.Core.dll", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("ScriptHookVDotNet.dll", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("ScriptHookVDotNet2.dll", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("ScriptHookVDotNet3.dll", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("NativeUI.dll", StringComparison.OrdinalIgnoreCase) ||
                        name.StartsWith("LemonUI", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("RuntimeScripts.compiled.dll", StringComparison.OrdinalIgnoreCase) ||
                        name.EndsWith(".mod.dll", StringComparison.OrdinalIgnoreCase)) continue;

                    try
                    {
                        Assembly asm = Assembly.LoadFrom(dll);
                        RegisterScriptsFromAssembly(asm, dll);
                    }
                    catch (Exception ex) { Log($"[DLL Error] {name}: {ex}"); }
                }

                CompileCsFilesInProcess(scriptsDir);
            }
            catch (Exception ex) { Log($"[Fatal Init Error] {ex}"); }
        }

        private static void CompileCsFilesInProcess(string scriptsDir)
        {
            string[] csFiles = Directory.GetFiles(scriptsDir, "*.cs");
            if (csFiles.Length == 0) return;

            try
            {
                string monoCSharpPath = Path.Combine(scriptsDir, "mono", "lib", "mono", "4.5", "Mono.CSharp.dll");
                if (!File.Exists(monoCSharpPath)) { Log("[CS Error] Mono.CSharp.dll missing"); return; }

                Assembly mcAsm = Assembly.LoadFrom(monoCSharpPath);
                Type settingsType = mcAsm.GetType("Mono.CSharp.CompilerSettings");
                Type printerType = mcAsm.GetType("Mono.CSharp.StreamReportPrinter");
                Type ctxType = mcAsm.GetType("Mono.CSharp.CompilerContext");
                Type evalType = mcAsm.GetType("Mono.CSharp.Evaluator");

                MethodInfo refAsm = evalType.GetMethod("ReferenceAssembly");
                var argTypes = (Type[])Array.CreateInstance(typeof(Type), 1);
                argTypes.SetValue(typeof(string), 0);
                MethodInfo runMethod = evalType.GetMethod("Run", argTypes);

                var loadedAsms = new HashSet<string>();
                foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies()) loadedAsms.Add(a.FullName);

                for (int i = 0; i < csFiles.Length; i++)
                {
                    string file = (string)csFiles.GetValue(i);
                    try
                    {
                        var sw = new StringWriter();
                        object settings = Activator.CreateInstance(settingsType);
                        object printer = Activator.CreateInstance(printerType, sw);
                        object ctx = Activator.CreateInstance(ctxType, settings, printer);
                        object eval = Activator.CreateInstance(evalType, ctx);

                        var p1 = (object[])Array.CreateInstance(typeof(object), 1);
                        p1.SetValue(Assembly.GetExecutingAssembly(), 0);
                        refAsm.Invoke(eval, p1);

                        string code = File.ReadAllText(file);
                        var codeArr = (object[])Array.CreateInstance(typeof(object), 1);
                        codeArr.SetValue(code, 0);
                        runMethod.Invoke(eval, codeArr);

                        string errors = sw.ToString();
                        if (!string.IsNullOrEmpty(errors)) Log($"[CS Compile Log] {Path.GetFileName(file)}: {errors}");

                        foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                        {
                            if (!loadedAsms.Contains(a.FullName))
                            {
                                loadedAsms.Add(a.FullName);
                                RegisterScriptsFromAssembly(a, file);
                            }
                        }
                    }
                    catch (Exception exFile) { Log($"[CS File Error] {Path.GetFileName(file)}: {exFile.InnerException ?? exFile}"); }
                }
            }
            catch (Exception ex) { Log($"[CS Host Error] {ex.InnerException ?? ex}"); }
        }

        private static void RegisterScriptsFromAssembly(Assembly asm, string sourcePath)
        {
            foreach (Type t in asm.GetTypes())
            {
                if (t.IsSubclassOf(typeof(Script)) && !t.IsAbstract)
                {
                    try
                    {
                        Script s = (Script)Activator.CreateInstance(t);
                        s.Filename = sourcePath;
                        _scripts.Add(s);
                        Log($"[Mono Loaded] {t.Name} from {Path.GetFileName(sourcePath)}");
                    }
                    catch (Exception ex)
                    {
                        Log($"[Init Error] {t.Name}: {ex.InnerException ?? ex}");
                    }
                }
            }
        }

        public static void TickAll()
        {
            try
            {
                if (!_loaded) InitializeAll();
                for (int i = 0; i < _scripts.Count; i++)
                {
                    try { _scripts[i].OnTickInternal(); }
                    catch { }
                }
            }
            catch (Exception ex) { Log($"[Tick Error] {ex}"); }
        }

        public static void Log(string msg)
        {
            try { File.AppendAllText("MiniDotNet_Mono.log", $"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}"); }
            catch { }
        }
    }
}
