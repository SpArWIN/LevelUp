using System.Buffers;
using System.Runtime.Serialization;
using NATS.Client.Core;
using ProtoBuf;

namespace Nats.Messages.Serialize;

public class ProtobufNetNatsSerializer<T> : INatsSerializer<T>
{
    private static readonly Type TypeOfT = typeof(T);
    
    public void Serialize(IBufferWriter<byte> bufferWriter, T value)
    {
        if (value is null)
        {
            return;
        }

        try
        {
            if (bufferWriter is ArrayBufferWriter<byte> arrayBufferWriter)
            {
                SerializeToBuffer(arrayBufferWriter, value);
            }
            else
            {
                SerializeToGenericBufferWriter(bufferWriter, value);
            }
        }
        catch (Exception ex)
        {
            throw new SerializationException($"Failed to serialize object of type {TypeOfT.FullName}", ex);
        }
    }
    
  

    public T? Deserialize(in ReadOnlySequence<byte> buffer)
    {
        if (buffer.IsEmpty)
        {
            return default;
        }

        try
        {
            return buffer.IsSingleSegment ? 
                DeserializeToSpan(buffer.FirstSpan) :
                DeserializeFromSequence(buffer);
        }
        catch (Exception ex)
        {
            throw new SerializationException($"Failed to deserialize to type {TypeOfT.FullName}", ex);
        }
    }

    public INatsSerializer<T> CombineWith(INatsSerializer<T> next)
    {
        throw new NotImplementedException();
    }

    private T? DeserializeToSpan(in ReadOnlySpan<byte> span)
    {
        using var memoryStream = new MemoryStream(span.Length);
        memoryStream.Write(span);
        memoryStream.Position = 0;
        return Serializer.Deserialize<T>(memoryStream);
    }

    private T? DeserializeFromSequence(in ReadOnlySequence<byte> buffer)
    {
        var array = ArrayPool<byte>.Shared.Rent((int)buffer.Length);
        try
        {
            buffer.CopyTo(array);
            using var memoryStream = new MemoryStream(array, 0, (int)buffer.Length);
            return Serializer.Deserialize<T>(memoryStream);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(array);
        }
    }

    private void SerializeToBuffer(IBufferWriter<byte> bufferWriter, in T value)
    {
        using var memoryStream = new MemoryStream();
        Serializer.Serialize(memoryStream, value);
        var  data = memoryStream.ToArray();
        var span = bufferWriter.GetSpan(data.Length);
        data.CopyTo(span);
        bufferWriter.Advance(data.Length);
    }
    
    private void SerializeToGenericBufferWriter(IBufferWriter<byte> bufferWriter, T value)
    {
        using var memoryStream = new MemoryStream();
        Serializer.Serialize(memoryStream, value);
        var data = memoryStream.ToArray();
        
        bufferWriter.Write(data);
    }
}