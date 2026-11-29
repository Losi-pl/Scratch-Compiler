using LLVMSharp.Interop;
using ScratchCompiler.Codegen.ValueTypes;

namespace ScratchCompiler.Codegen;

internal static class Helpers
{
    public static LLVMValueRef BuildCall2(this in LLVMBuilderRef builder, LLVMMethod method, LLVMValueRef[] args, string name = "")
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(name);
        
        if(args.Length != method.ParamTypes.Length)
            throw new ArgumentException("The number of arguments does not match the number of parameters", nameof(args));
        /*for (int i = 0; i < args.Length; i++) TODO See how to fix this
        {
            var t = args[i].TypeOf;
            if (t == method.ParamTypes[i])
                continue;
            throw new ArgumentException($"Type of argument {i} does not mach: {t} != {method.ParamTypes[i]}");
        }*/
        
        return builder.BuildCall2(method.FunctionType, method.Function, args, name);
    }
    public static LLVMValueRef CreateGlobalConstString(this in LLVMBuilderRef _, string value, string name = "")
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(name);
        
        unsafe
        {
            using var text = new MarshaledString(value);
            
            var contentTy  = LLVMTypeRef.CreateArray(Generator.Current.Context.Int8Type, (uint)(text.Length + 1));
            var contentCst = LLVM.ConstStringInContext2(Generator.Current.Context, text, (uint)text.Length, 0);

            var @const = Generator.Current.Module.AddGlobal(contentTy, name);
            LLVM.SetInitializer(@const, contentCst);
            LLVM.SetGlobalConstant(@const, 1);
            LLVM.SetLinkage(@const, LLVMLinkage.LLVMPrivateLinkage);
            LLVM.SetUnnamedAddr(@const, (int)LLVMUnnamedAddr.LLVMGlobalUnnamedAddr);
            LLVM.SetAlignment(@const, 1);
            return @const;
        }
    }

    extension(LLVMTypeRef typeRef)
    {
        public static LLVMTypeRef CreateStruct(ReadOnlySpan<LLVMTypeRef> fields, bool packed, string name)
        {
            if (string.IsNullOrEmpty(name))
                return LLVMTypeRef.CreateStruct(fields, packed);
            else unsafe
            {
                using var n = new MarshaledString(name);
                var strType = LLVM.StructCreateNamed(Generator.Current.Context, n);
                if (fields.IsEmpty) return strType;
                
                LLVMOpaqueType** fieldsPtr = stackalloc LLVMOpaqueType*[fields.Length];
                for (var i = 0; i < fields.Length; i++)
                    fieldsPtr[i] = fields[i];

                LLVM.StructSetBody(strType, fieldsPtr, (uint)fields.Length, packed ? 1 : 0);

                return strType;
            }
        }
    }

    extension(LLVMValueRef valueRef)
    {
        public static LLVMValueRef CreateConst<T>(T value) where T : struct
        {
            return value switch
            {
                bool b => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int1Type, b ? 1u : 0),
                byte i8 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int8Type, i8),
                char i16 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int16Type, i16),
                ushort i16 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int16Type, i16),
                uint i32 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int32Type, i32),
                ulong i64 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int64Type, i64),
                float f => LLVMValueRef.CreateConstReal(Generator.Current.Context.FloatType, f),
                double d => LLVMValueRef.CreateConstReal(Generator.Current.Context.DoubleType, d),
                sbyte i8 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int8Type, (ulong)i8, true),
                short i16 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int16Type, (ulong)i16, true),
                int i32 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int32Type, (ulong)i32, true),
                long i64 => LLVMValueRef.CreateConstInt(Generator.Current.Context.Int64Type, (ulong)i64, true),
                _ => throw new NotSupportedException($"Value of type {value.GetType()} is not supported")
            };
        }
    }

    extension(LLVMModuleRef moduleRef)
    {
        public LLVMValueRef BuildGlobalString(string value, string name = "")
        {
            ArgumentNullException.ThrowIfNull(value);
            ArgumentNullException.ThrowIfNull(name);
        
            unsafe
            {
                using var text = new MarshaledString(value);
            
                var contentTy  = LLVMTypeRef.CreateArray(Generator.Current.Context.Int8Type, (uint)(text.Length + 1));
                var contentCst = LLVM.ConstStringInContext2(Generator.Current.Context, text, (uint)text.Length, 0);

                var @const = moduleRef.AddGlobal(contentTy, name);
                LLVM.SetInitializer(@const, contentCst);
                LLVM.SetGlobalConstant(@const, 1);
                LLVM.SetLinkage(@const, LLVMLinkage.LLVMPrivateLinkage);
                LLVM.SetUnnamedAddr(@const, (int)LLVMUnnamedAddr.LLVMGlobalUnnamedAddr);
                LLVM.SetAlignment(@const, 1);
                return @const;
            }
        }

        public LLVMMethod CreateMethod(LLVMTypeRef returnType, string name, params LLVMTypeRef[] arguments)
        {
            var f = LLVMTypeRef.CreateFunction(returnType, arguments, false);
            var ft = moduleRef.AddFunction(name, f);

            return new(ft, f, returnType, arguments, false);
        }
    }

    private static readonly Lazy<LLVMMethod> LifetimeStart = new(() => { unsafe
    {
        using var mName = new MarshaledString("llvm.lifetime.start");
        var id = LLVM.LookupIntrinsicID(mName.Value, (nuint)mName.Length);
        var args = new[] { Generator.Current.Libs.PointerType };
        var fun = Generator.Current.Module.GetIntrinsicDeclaration(id, args);
        return new(fun, fun.GlobalValueType, Generator.Current.Context.VoidType, args, false);
    }});
    
    private static readonly Lazy<LLVMMethod> LifetimeEnd = new(() => { unsafe
    {
        using var mName = new MarshaledString("llvm.lifetime.end");
        var id = LLVM.LookupIntrinsicID(mName.Value, (nuint)mName.Length);
        var args = new[] { Generator.Current.Libs.PointerType };
        var fun = Generator.Current.Module.GetIntrinsicDeclaration(id, args);
        return new(fun, fun.GlobalValueType, Generator.Current.Context.VoidType, args, false);
    }});
    
    extension(LLVMBuilderRef builder)
    {
        // ReSharper disable UnusedMethodReturnValue.Global, InconsistentNaming
        public LLVMValueRef BuildLifetimeStart(LLVMValueRef ptr, string name = "") => builder.BuildCall2(LifetimeStart.Value, [ptr], name);
        public LLVMValueRef BuildLifetimeEnd(LLVMValueRef ptr, string name = "") => builder.BuildCall2(LifetimeEnd.Value, [ptr], name);

        public LLVMValueRef BuildArrayAllocaFirst(LLVMTypeRef Ty, uint Count, string Name = "") => BuildArrayAllocaFirst(builder, Ty, LLVMValueRef.CreateConst(Count), Name);
        public LLVMValueRef BuildArrayAllocaFirst(LLVMTypeRef Ty, LLVMValueRef Val, string Name = "") 
        {
            var marker = (block: builder.InsertBlock, pointer: builder.BuildRetVoid());
            if (marker.pointer == marker.block.FirstInstruction)
            {
                var alloca = builder.BuildArrayAlloca(Ty, Val, Name);
                unsafe { LLVM.InstructionEraseFromParent(marker.pointer); }
                return alloca;
            }
            else
            {
                var beginning = marker.block.FirstInstruction;
                if(beginning.IsAAllocaInst != null)
                    while (beginning.NextInstruction != null && beginning.NextInstruction.IsAAllocaInst != null)
                    {
                        beginning = beginning.NextInstruction;
                        if (beginning.NextInstruction == marker.pointer)
                            break;
                    }
                        
                builder.Position(marker.block, beginning.NextInstruction);
                var alloca = builder.BuildArrayAlloca(Ty, Val, Name);
                
                if (marker.pointer == marker.block.LastInstruction) 
                {         
                    unsafe { LLVM.InstructionEraseFromParent(marker.pointer); }
                    builder.PositionAtEnd(marker.block);
                }
                else 
                {
                    builder.PositionBefore(marker.pointer.NextInstruction);
                    unsafe { LLVM.InstructionEraseFromParent(marker.pointer); }
                }

                return alloca;
            }
        }
        public LLVMValueRef BuildAllocaFirst(LLVMTypeRef Ty, string Name = "") 
        {
            var marker = (block: builder.InsertBlock, pointer: builder.BuildRetVoid());
            if (marker.pointer == marker.block.FirstInstruction)
            {
                var alloca = builder.BuildAlloca(Ty, Name);
                unsafe { LLVM.InstructionEraseFromParent(marker.pointer); }
                return alloca;
            }
            else
            {
                var beginning = marker.block.FirstInstruction;
                if (beginning.IsAAllocaInst != null)
                    while (beginning.NextInstruction != null && beginning.NextInstruction.IsAAllocaInst != null)
                    {
                        beginning = beginning.NextInstruction;
                        if (beginning.NextInstruction == marker.pointer)
                            break;
                    }

                builder.Position(marker.block, beginning.NextInstruction);
                var alloca = builder.BuildAlloca(Ty, Name);

                if (marker.pointer == marker.block.LastInstruction)
                {
                    unsafe { LLVM.InstructionEraseFromParent(marker.pointer); }
                    builder.PositionAtEnd(marker.block);
                }
                else
                {
                    builder.PositionBefore(marker.pointer.NextInstruction);
                    unsafe { LLVM.InstructionEraseFromParent(marker.pointer); }
                }

                return alloca;
            }
        }
        // ReSharper restore UnusedMethodReturnValue.Global, InconsistentNaming
    }
    
    public static void BuildPrintLine(this LLVMBuilderRef builder, CharPointer text, string name = "") =>
        builder.BuildCall2(Generator.Current.Libs.Puts, [text], name);
    public static CharPointer BuildStrCombine(this LLVMBuilderRef builder, CharPointer left, CharPointer right, string name = "") =>
        builder.BuildCall2(Generator.Current.Libs.OperatorJoin, [left, right], name);
    public static CharPointer BuildStrCombine(this LLVMBuilderRef builder, CharPointer left, CharPointer center, CharPointer right, string name = "") =>
        builder.BuildCall2(Generator.Current.Libs.CombineStrings3, [left, center, right], name);
}