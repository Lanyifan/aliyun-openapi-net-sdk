/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */
using System;
using System.Collections.Generic;

using Aliyun.Acs.Core.Transform;
using Aliyun.Acs.Dypnsapi.Model.V20170525;

namespace Aliyun.Acs.Dypnsapi.Transform.V20170525
{
    public class GetSmsAuthTokensResponseUnmarshaller
    {
        public static GetSmsAuthTokensResponse Unmarshall(UnmarshallerContext _ctx)
        {
			GetSmsAuthTokensResponse getSmsAuthTokensResponse = new GetSmsAuthTokensResponse();

			getSmsAuthTokensResponse.HttpResponse = _ctx.HttpResponse;
			getSmsAuthTokensResponse.Message = _ctx.StringValue("GetSmsAuthTokens.Message");
			getSmsAuthTokensResponse.RequestId = _ctx.StringValue("GetSmsAuthTokens.RequestId");
			getSmsAuthTokensResponse.Code = _ctx.StringValue("GetSmsAuthTokens.Code");

			GetSmsAuthTokensResponse.GetSmsAuthTokens_Data data = new GetSmsAuthTokensResponse.GetSmsAuthTokens_Data();
			data.StsAccessKeyId = _ctx.StringValue("GetSmsAuthTokens.Data.StsAccessKeyId");
			data.StsToken = _ctx.StringValue("GetSmsAuthTokens.Data.StsToken");
			data.BizToken = _ctx.StringValue("GetSmsAuthTokens.Data.BizToken");
			data.ExpireTime = _ctx.LongValue("GetSmsAuthTokens.Data.ExpireTime");
			data.StsAccessKeySecret = _ctx.StringValue("GetSmsAuthTokens.Data.StsAccessKeySecret");
			getSmsAuthTokensResponse.Data = data;
        
			return getSmsAuthTokensResponse;
        }
    }
}
