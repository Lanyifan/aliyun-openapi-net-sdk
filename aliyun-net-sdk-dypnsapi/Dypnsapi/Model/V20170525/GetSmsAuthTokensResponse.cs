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
using System.Collections.Generic;
using Newtonsoft.Json;
using Aliyun.Acs.Core;

namespace Aliyun.Acs.Dypnsapi.Model.V20170525
{
	public class GetSmsAuthTokensResponse : AcsResponse
	{

		private string message;

		private string requestId;

		private string code;

		private GetSmsAuthTokens_Data data;

		public string Message
		{
			get
			{
				return message;
			}
			set	
			{
				message = value;
			}
		}

		public string RequestId
		{
			get
			{
				return requestId;
			}
			set	
			{
				requestId = value;
			}
		}

		public string Code
		{
			get
			{
				return code;
			}
			set	
			{
				code = value;
			}
		}

		public GetSmsAuthTokens_Data Data
		{
			get
			{
				return data;
			}
			set	
			{
				data = value;
			}
		}

		public class GetSmsAuthTokens_Data
		{

			private string stsAccessKeyId;

			private string stsToken;

			private string bizToken;

			private long? expireTime;

			private string stsAccessKeySecret;

			public string StsAccessKeyId
			{
				get
				{
					return stsAccessKeyId;
				}
				set	
				{
					stsAccessKeyId = value;
				}
			}

			public string StsToken
			{
				get
				{
					return stsToken;
				}
				set	
				{
					stsToken = value;
				}
			}

			public string BizToken
			{
				get
				{
					return bizToken;
				}
				set	
				{
					bizToken = value;
				}
			}

			public long? ExpireTime
			{
				get
				{
					return expireTime;
				}
				set	
				{
					expireTime = value;
				}
			}

			public string StsAccessKeySecret
			{
				get
				{
					return stsAccessKeySecret;
				}
				set	
				{
					stsAccessKeySecret = value;
				}
			}
		}
	}
}
