using System;
using FluentAssertions;
using OmniSharp.Extensions.JsonRpc;
using OmniSharp.Extensions.LanguageServer.Client;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Shared;
using OmniSharp.Extensions.LanguageServer.Server;
using OmniSharp.Extensions.LanguageServer.Shared;
using Xunit;

namespace Lsp.Tests
{
    public class LspHandlerTypeDescriptorProviderTests
    {
        private static readonly LspHandlerTypeDescriptorProvider Provider = new(
            new[]
            {
                typeof(FoundationTests).Assembly,
                typeof(LanguageServer).Assembly,
                typeof(LanguageClient).Assembly,
                typeof(IRegistrationManager).Assembly,
                typeof(LspRequestRouter).Assembly,
            }
        );

        [Theory]
        [InlineData(typeof(CallHierarchyPrepareParams), TextDocumentNames.PrepareCallHierarchy)]
        [InlineData(typeof(CallHierarchyIncomingCallsParams), TextDocumentNames.CallHierarchyIncoming)]
        [InlineData(typeof(CallHierarchyOutgoingCallsParams), TextDocumentNames.CallHierarchyOutgoing)]
        public void Should_UseMethodFromRequestParamsAttribute(Type requestType, string expectedMethod)
        {
            Provider.GetMethodName(requestType).Should().Be(expectedMethod);
        }
    }
}
