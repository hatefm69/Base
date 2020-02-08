using Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace Services.Services.SMS.Magfa
{
    class ErrorCodes
    {
        public static String getDescriptionForCode(int code)
        {
            switch (code)
            {
                case -1:
                    return "The target of report is not available(e.g. no message is associated with entered IDs)";
                case 1:
                    return "the Strings You presented as recipient numbers are not valid phone numbers, please check'em again";
                case 2:
                    return "the Strings You presented as sender numbers(3000-blah blah blahs) are not valid numbers, please check'em again";
                case 3:
                    return "are You sure You've entered the right encoding for this message? You can try other encodings to bypass this error code";
                case 4:
                    return "entered MessageClass is not valid. for a normal MClass, leave this entry empty";
                case 6:
                    return "entered UDH is invalid. in order to send a simple message, leave this entry empty";
                case 12:
                    return "you're trying to use a service from another account??? check your UN/Password/NumberRange again";
                case 13:
                    return "check the text of your message. it seems to be null.";
                case 14:
                    return "Your credit's not enough to send this message. you might want to buy some credit.call ";
                case 15:
                    return "something bad happened on server side, you might want to call MAGFA Support about this:";
                case 16:
                    return "Your account is not active right now, call -- to activate it";
                case 17:
                    return "looks like Your account's reached its expiration time, call -- for more information";
                case 18:
                    return "the combination of entered Username/Password/Domain is not valid. check'em again";
                case 19:
                    return "You're not entering the correct combination of Username/Password";
                case 20:
                    return "check the service type you're requesting. we don't get what service you want to use. your sender number might be wrong, too.";
                case 22:
                    return "your current number range doesn't have the permission to use Webservices";
                case 23:
                    return "Sorry, Server's under heavy traffic pressure, try testing another time please";
                case 24:
                    return "entered message-id seems to be invalid, are you sure You entered the right thing?";
                case 106:
                    return "array of recipient numbers must have at least one member";
                case 107:
                    return "the maximum number of recipients per message is 90";
                case 108:
                    return "array of sender numbers must have at least one member";
                case 103:
                    return "This error happens when you have more than one " +
                            "sender-number for message. when you have more than one sender number, for each sender-number you must " +
                            "define a recipient number...";
                case 101:
                    return "when you have N > 1 texts to send, you have to define N recipient-numbers...";
                case 104:
                    return "this happens when you try to define UDHs for your messages. in this case you must define one recipient number for each udh";
                case 102:
                    return "this happens when you try to define MClasses for your messages. in this case you must define one recipient number for each MClass";
                case 109:
                    return "this happens when you try to define encodings for your messages. in this case you must define one recipient number for each Encoding";
                case 110:
                    return "this happens when you try to define checking-message-ids for your messages. in this case you must define one recipient number for each checking-message-id";
                default:
                    return "";
            }
        }

        public static int MAX_VALUE = 1000;

    }
    class RequestHandler
    {
        private String proxyHostAddress;
        private int proxyHostPort;
        private String proxyUsername;
        private String proxyPassword;
        private Boolean useProxy;
        public RequestHandler(String proxyHostAddress, int proxyHostPort, String proxyUsername, String proxyPassword)
        {
            this.proxyHostAddress = proxyHostAddress;
            this.proxyHostPort = proxyHostPort;
            this.proxyUsername = proxyUsername;
            this.proxyPassword = proxyPassword;
            this.useProxy = true;
        }

        public RequestHandler()
        {
            this.useProxy = false;
        }
        public String get(String urlString)
        {
            System.Console.WriteLine("sending url: " + urlString);
            // used to build entire input
            StringBuilder sb = new StringBuilder();

            // used on each read operation
            byte[] buf = new byte[8192];

            // prepare the web page we will be asking for
            HttpWebRequest request = (HttpWebRequest)
                WebRequest.Create(urlString);

            //setting proxy settings
            if (useProxy)
            {
                WebProxy localProxy = new WebProxy(proxyHostAddress, proxyHostPort);
                localProxy.BypassProxyOnLocal = true;
                localProxy.Credentials = new System.Net.NetworkCredential(proxyUsername, proxyPassword);
                request.Proxy = localProxy;
            }

            // execute the request
            HttpWebResponse response = (HttpWebResponse)
                request.GetResponse();

            // we will read data via the response stream
            Stream resStream = response.GetResponseStream();

            string tempString = null;
            int count = 0;

            do
            {
                // fill the buffer with data
                count = resStream.Read(buf, 0, buf.Length);

                // make sure we read some data
                if (count != 0)
                {
                    // translate from bytes to ASCII text
                    tempString = Encoding.ASCII.GetString(buf, 0, count);

                    // continue building the string
                    sb.Append(tempString);
                }
            }
            while (count > 0); // any more data to read?

            // print out page source
            return sb.ToString();
        }
    }
   public class MagfaSMS: ISMS, IScopedDependency
    {
        private readonly String username;
        private readonly String password;
        private readonly String domain;
        private readonly RequestHandler requestHandler;
        private readonly string sndNumTextBox;
        private readonly string udh;
        private readonly string coding;
        private readonly string chkMessageId;

        public MagfaSMS(string userName,string password,string domain,string Host,int proxy_port,string proxyUsername, string proxyPassword,string sndNumTextBox,string chkMessageId,string coding,string udh)
        {
            this.username = userName;
            this.password = password;
            this.domain = domain;
            this.sndNumTextBox = sndNumTextBox;
            this.udh = udh;
            this.coding = coding;
            this.chkMessageId = chkMessageId;

            String proxyHost = Host;
            if (proxyHost.Length == 0)
            {
                requestHandler = new RequestHandler();
            }
            else
            {
                requestHandler = new RequestHandler(proxyHost, proxy_port, proxyUsername, proxyPassword);
            }
        }
        private String generateDateString()
        {
            return "[" + System.DateTime.Now.ToLongTimeString() + "]  -  ";
        }
        private string sendMessage(string recNum ,string message,string udh,string coding,string chkMessageId)
        {
            var messageResult = string.Empty;
            try
            {
               
                String enqueueUrl = UrlGenerator.generateEnqueueUrl(
                username,
                password,
                domain,
                sndNumTextBox ,
                recNum,
                message,
                udh,
                coding,
                chkMessageId
                );
                String messageId = requestHandler.get(enqueueUrl);
                int returnValue = int.Parse(messageId);
      
                if (returnValue <= ErrorCodes.MAX_VALUE)
                {
                    messageResult=generateDateString() + "Error occurred, code: " + messageId + ", " + ErrorCodes.getDescriptionForCode(returnValue);
                }
                else
                {
                    messageResult += "\n" + generateDateString() + messageId;
                    //MessageIdForStatusTextBox.Text = generateDateString() + messageId;
                }
            }
            catch (Exception exception)
            {
                messageResult += generateDateString() + "EXCEPTION CAUGHT:\n" + exception;
            }
            finally
            {
            
                //enqueueButton.Text = "Enqueue";
            }
            return message;
        }

        public string send(string number, string message)
        {
           return sendMessage(number, message, udh, coding, chkMessageId);
        }
    }
}
