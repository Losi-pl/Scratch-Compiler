using LLVMSharp.Interop;
using ScratchCompiler.Codegen.ValueTypes;

namespace ScratchCompiler.Codegen;

internal class LibraryParts
{

    #region System

        public readonly LLVMTypeRef PointerType;
        public readonly LLVMValueRef Nullptr;
        public readonly LLVMAttributeRef HotAttribute;
        public readonly LLVMMethod Puts;
        public readonly LLVMMethod Malloc;
        public readonly LLVMMethod AlignedMalloc;
        public readonly LLVMMethod ExitApp;
        public readonly LLVMMethod RunApp;
        public readonly LLVMMethod InitWindow;
        public readonly LLVMMethod GlobalTimer;
        public readonly LLVMMethod RandomDouble;
        public readonly LLVMMethod RandomInt;

    #endregion

    #region Scratch

        public readonly LLVMMethod ScratchInit;
        public readonly LLVMMethod CombineStrings3;
        public readonly LLVMMethod CastDoubleToString;
        public readonly LLVMMethod CastIntToString;

        public readonly StructType ActorStruct;
        public readonly StructType ScriptHolder;
        public readonly StructType ScriptEvents;
        public readonly StructType ListHandler;
        
        public readonly LLVMMethod RegisterActor;
        
        public readonly LLVMMethod GetActorIterator;
        public readonly LLVMMethod ConstructActor;
        public readonly LLVMMethod GetActorCount;
        public readonly LLVMMethod GetActors;
        public readonly LLVMMethod IterateNext;
        
        public readonly LLVMMethod ConstructScript;
        public readonly LLVMMethod RunScript;

        public readonly LLVMMethod CreateCostumeStorage;
        public readonly LLVMMethod LoadCostumeFromData;
        public readonly LLVMMethod LoadCostumeFromSvg;
        
    #endregion
    
    #region Motion 
    // ReSharper disable InconsistentNaming
    
        public readonly LLVMMethod MotionSetX;
        public readonly LLVMMethod MotionSetY;
        public readonly LLVMMethod MotionRotationStyle;
        public readonly LLVMMethod MotionPointInDirection;
        public readonly LLVMMethod MotionPointTowards;
        
        public readonly LLVMMethod MotionMoveSteps;
        public readonly LLVMMethod MotionMoveToXY;
        public readonly LLVMMethod MotionBeginGlideTo;
        public readonly LLVMMethod MotionGlideTo;
    
    // ReSharper restore InconsistentNaming
    #endregion

    #region Looks

        public readonly LLVMMethod LooksSay;
        public readonly LLVMMethod LooksThink;

    #endregion

    #region Operators

        public readonly LLVMMethod OperatorJoin;

    #endregion

    #region Sensing

        public readonly LLVMMethod SensingTimer;
        public readonly LLVMMethod SensingResetTimer;
        public readonly LLVMMethod SensingMouseX;
        public readonly LLVMMethod SensingMouseY;
        public readonly LLVMMethod SensingMouse;

    #endregion
    
    public LibraryParts(CodegenTools tools)
    {
        PointerType = tools.Context.CreatePointerType(0);
        Nullptr = LLVMValueRef.CreateConstPointerNull(PointerType);
        Puts = LLVMMethod.CreateMethod(tools.Context.VoidType, "puts", [LLVMTypeRef.CreatePointer(tools.Context.Int8Type, 0)]);
        Malloc = LLVMMethod.CreateMethod(PointerType, "malloc", [tools.Context.Int64Type]);
        AlignedMalloc = LLVMMethod.CreateMethod(PointerType, "_aligned_malloc", [tools.Context.Int64Type, tools.Context.Int64Type]);
        ExitApp = LLVMMethod.CreateMethod(tools.Context.VoidType, "_exit", [tools.Context.Int32Type]);
        RunApp = LLVMMethod.CreateMethod(tools.Context.VoidType, "start_app", []);
        InitWindow = LLVMMethod.CreateMethod(tools.Context.VoidType, "create_window", [PointerType]);
        RandomDouble = LLVMMethod.CreateMethod(tools.Context.DoubleType, "random_double", [tools.Context.DoubleType, tools.Context.DoubleType]);
        RandomInt = LLVMMethod.CreateMethod(tools.Context.Int32Type, "random_int", [tools.Context.Int32Type, tools.Context.Int32Type]);
        SensingMouse = LLVMMethod.CreateMethod(tools.Context.VoidType, "mouse_position", [PointerType]);
        
        {
            ListHandler = StructType.CreateListHandler();
            ScriptEvents = StructType.Create(new[] {
                PointerType,                // Script update's
                PointerType,                // Run OnStart's
                PointerType                 // Run OnKey's
            }, false, "Scratch::Script::Events");
            ScriptHolder = StructType.Create(new[] {
                tools.Context.Int32Type,    // uint script_point
                tools.Context.Int32Type,    // uint stack_size
                PointerType                 // void* method_stack
            }, false, "Scratch::Script");
            ActorStruct = StructType.Create(new[] {
                PointerType,                // #0 char* name
                tools.Context.DoubleType,   // #1 double pos_x
                tools.Context.DoubleType,   // #2 double pos_y
                ScriptEvents.Pointer,       // #3 Events* script_events
                ScriptHolder.Pointer,       // #4 Script* scripts
                tools.Context.Int32Type,    // #5 uint script_count
                tools.Context.Int32Type,    // #6 uint current_costume
                tools.Context.DoubleType,   // #7 double scale
                PointerType,                // #8 Costumes[] costumes
                tools.Context.DoubleType,   // #9 double direction
                tools.Context.Int8Type      // #10 rotation_style;
            }, false, "Scratch::Actor");
            
            GetActorIterator = LLVMMethod.CreateMethod(tools.Context.VoidType, "?begin_actor_iteration@@YA?AV?$_List_iterator@V?$_List_val@U?$_List_simple_types@PEAX@std@@@std@@@std@@XZ", [ListHandler.Pointer]);
            IterateNext = LLVMMethod.CreateMethod(ActorStruct.Pointer, "get_iteration_next", [ListHandler.Pointer, PointerType, tools.Context.Int1Type]);
            ConstructScript = LLVMMethod.CreateMethod(tools.Context.VoidType, "??0Script@@QEAA@I@Z", [ScriptHolder.Pointer, tools.Context.Int32Type]);
            RunScript = LLVMMethod.CreateMethod(tools.Context.VoidType, "run_actor_script", [ScriptHolder.Pointer, tools.Context.Int32Type]);
            RegisterActor = LLVMMethod.CreateMethod(tools.Context.VoidType, "register_new_actor", [ActorStruct.Pointer]);
            GlobalTimer  = LLVMMethod.CreateMethod(tools.Context.DoubleType, "global_timer", []);
            GetActorCount = LLVMMethod.CreateMethod(tools.Context.Int32Type, "actor_count", []);
            GetActors = LLVMMethod.CreateMethod(PointerType, "get_actors", []);
            ConstructActor = LLVMMethod.CreateMethod(tools.Context.VoidType, "construct_actor", ActorStruct.Pointer, PointerType, 
                ScriptEvents.Pointer, tools.Context.DoubleType, tools.Context.DoubleType, tools.Context.Int32Type, 
                PointerType, tools.Context.Int32Type, tools.Context.DoubleType, tools.Context.DoubleType, tools.Context.Int8Type);
            
            MotionSetX = LLVMMethod.CreateMethod(tools.Context.VoidType, "?set_x@Actor@@QEAAXN@Z", [ActorStruct.Pointer, tools.Context.DoubleType]);
            MotionSetY = LLVMMethod.CreateMethod(tools.Context.VoidType, "?set_y@Actor@@QEAAXN@Z", [ActorStruct.Pointer, tools.Context.DoubleType]);
            MotionRotationStyle = LLVMMethod.CreateMethod(tools.Context.VoidType, "?set_rotation_style@Actor@@QEAAXD@Z", [ActorStruct.Pointer, tools.Context.Int8Type]);
            MotionPointInDirection = LLVMMethod.CreateMethod(tools.Context.VoidType, "?set_direction@Actor@@QEAAXN@Z", [ActorStruct.Pointer, tools.Context.DoubleType]);
            MotionPointTowards = LLVMMethod.CreateMethod(tools.Context.VoidType, "motion_point_towards", [ActorStruct.Pointer, tools.Context.DoubleType, tools.Context.DoubleType]);
            MotionMoveToXY = LLVMMethod.CreateMethod(tools.Context.VoidType, "motion_goto_xy", [ActorStruct.Pointer, tools.Context.DoubleType, tools.Context.DoubleType]);
            MotionBeginGlideTo = LLVMMethod.CreateMethod(tools.Context.VoidType, "motion_begin_glide_to", [ActorStruct.Pointer, PointerType, tools.Context.DoubleType, tools.Context.DoubleType, tools.Context.DoubleType]);
            MotionGlideTo = LLVMMethod.CreateMethod(tools.Context.Int1Type, "motion_glide_to", [ActorStruct.Pointer, PointerType]);
            MotionMoveSteps = LLVMMethod.CreateMethod(tools.Context.VoidType, "motion_move_steps", [ActorStruct.Pointer, tools.Context.DoubleType]);
            LooksSay = LLVMMethod.CreateMethod(tools.Context.VoidType, "looks_say", [PointerType, PointerType]);
            LooksThink = LLVMMethod.CreateMethod(tools.Context.VoidType, "looks_think", [PointerType, PointerType]);
            OperatorJoin = LLVMMethod.CreateMethod(PointerType, "operator_join", [PointerType, PointerType]);
            SensingTimer  = LLVMMethod.CreateMethod(tools.Context.DoubleType, "sensing_timer", []);
            SensingResetTimer  = LLVMMethod.CreateMethod(tools.Context.DoubleType, "sensing_reset_timer", []);
            SensingMouseX  = LLVMMethod.CreateMethod(tools.Context.Int32Type, "sensing_mouse_x", []);
            SensingMouseY  = LLVMMethod.CreateMethod(tools.Context.Int32Type, "sensing_mouse_y", []);
            
            CreateCostumeStorage = LLVMMethod.CreateMethod(PointerType, "create_costume_storage", [tools.Context.Int32Type]);
            LoadCostumeFromData = LLVMMethod.CreateMethod(tools.Context.VoidType, "load_costume_data", [PointerType, tools.Context.Int32Type, PointerType, tools.Context.Int64Type, PointerType]);
            LoadCostumeFromSvg = LLVMMethod.CreateMethod(tools.Context.VoidType, "load_costume_svg", [PointerType, tools.Context.Int32Type, PointerType, PointerType]);
        }
        
        {
            ScratchInit = LLVMMethod.CreateMethod(tools.Context.VoidType, "scratch_init", []);
            CombineStrings3 = LLVMMethod.CreateMethod(PointerType, "combineStrings_3", [PointerType, PointerType, PointerType]);
            CastDoubleToString = LLVMMethod.CreateMethod(PointerType, "cast_double_to_string", [tools.Context.DoubleType]);
            CastIntToString = LLVMMethod.CreateMethod(PointerType, "cast_int_to_string", [tools.Context.Int32Type]);
        }

        HotAttribute = tools.Context.CreateEnumAttribute("hot", 0);
    }
}