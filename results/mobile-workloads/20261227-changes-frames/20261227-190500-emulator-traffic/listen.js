// Counts what the Firestore emulator sends a listener for each write, with no phone and no Firestore SDK involved.
// It listens over gRPC while one document of the collection is updated <hz> times a second. Written for one check, not
// maintained. It borrows the gRPC packages inside an installed firebase-tools. fs.proto holds only the fields it reads.
//   FIREBASE_TOOLS=<path to the firebase-tools package> FIRESTORE_PORT=8181 node listen.js <docs> <hz> <writes> [limit]
if(!process.env.FIREBASE_TOOLS){console.error("Set FIREBASE_TOOLS to the installed firebase-tools package.");process.exit(2)}
const N=process.env.FIREBASE_TOOLS+"/node_modules/";
const grpc=require(N+"@grpc/grpc-js"),http=require("http");
const [docs,hz,writes,limit]=process.argv.slice(2).map(Number),DB="projects/demo-peerless/databases/(default)",PORT=Number(process.env.FIRESTORE_PORT||8181);
const agent=new http.Agent({keepAlive:true}),col=`host${docs}x${limit||0}x${Date.now()}`;
const commit=w=>new Promise((ok,no)=>{const r=http.request({host:"127.0.0.1",port:PORT,path:`/v1/${encodeURI(DB)}/documents:commit`,method:"POST",agent,headers:{Authorization:"Bearer owner","Content-Type":"application/json"}},s=>{let b="";s.on("data",d=>b+=d);s.on("end",()=>s.statusCode==200?ok():no(new Error(b)))});r.on("error",no);r.end(JSON.stringify({writes:w}))});
const S=s=>({stringValue:s}),I=n=>({integerValue:String(n)}),D=d=>({doubleValue:d}),id=i=>"doc"+String(i).padStart(5,"0"),TS=t=>({timestampValue:new Date(t).toISOString()});
const M=f=>({mapValue:{fields:f}}),A=v=>({arrayValue:{values:v}});
const doc=i=>({name:S("Item "+String(i).padStart(5,"0")),description:S(`Item ${i} is a realistic benchmark document with a description long enough to look like user text.`),ownerId:S("user-001"),status:S("active"),createdAt:TS(1767225600000),updatedAt:TS(1767225600000),score:D(Math.random()*100),rating:D(3.5),count:I(12345+i),version:I(1),active:{booleanValue:true},owner:{referenceValue:DB+"/documents/users/user-001"},tags:A(["alpha","beta","gamma","delta","epsilon"].map(S)),location:M({lat:D(42.123),lng:D(-83.5),geohash:S("dpsb001")}),stats:M({views:I(1),likes:I(2),history:A([0,1,2].map(k=>M({at:TS(1767225600000+k*3.6e6),value:D(Math.random())})))}),attachments:A([0,1].map(k=>M({name:S(`file-${i}-${k}.jpg`),size:I(1e6),url:S(`https://example.invalid/${i}/${k}.jpg`)})))});
const pc=(v,p)=>{v=[...v].sort((a,b)=>a-b);return v.length?v[Math.max(0,Math.ceil(p*v.length)-1)]:NaN};
(async()=>{
 for(let i=0;i<docs;i+=100){const w=[];for(let k=i;k<Math.min(docs,i+100);k++)w.push({update:{name:`${DB}/documents/${col}/${id(k)}`,fields:doc(k)}});await commit(w)}
 let bytes=0;
 const Client=grpc.makeGenericClientConstructor({Listen:{path:"/google.firestore.v1.Firestore/Listen",requestStream:true,responseStream:true,requestSerialize:m=>ser(m),responseDeserialize:b=>{bytes+=b.length;return des(b)}}});
 const pb=require(N+"protobufjs"),root=pb.loadSync(__dirname+"/fs.proto"),RQ=root.lookupType("google.firestore.v1.ListenRequest"),RS=root.lookupType("google.firestore.v1.ListenResponse");
 function ser(m){return Buffer.from(RQ.encode(RQ.fromObject(m)).finish())} function des(b){return RS.toObject(RS.decode(b),{longs:Number})}
 const c=new Client(`127.0.0.1:${PORT}`,grpc.credentials.createInsecure(),{"grpc.max_receive_message_length":-1}),md=new grpc.Metadata();md.set("authorization","Bearer owner");md.set("google-cloud-resource-prefix",DB);
 const s=c.Listen(md),sent={},lat=[];let changes=0,latest=0,ready,snaps=0,inWin=false,firstBytes=0,firstChanges=0,lastAt=0,behind=[];
 const rdy=new Promise(r=>ready=r);let done,fin=new Promise(r=>done=r);
 s.on("error",e=>{if(e.code!==1){console.log("listen error",e.message);process.exit(1)}});
 s.on("data",m=>{
  if(m.documentChange){changes++;const v=m.documentChange.document.fields?.version?.integerValue;if(m.documentChange.document.name.endsWith("/"+id(0)))latest=v}
  const t=m.targetChange;if(t&&!(t.targetIds||[]).length&&t.readTime){snaps++;if(!inWin){if(changes>=(limit||docs)){firstBytes=bytes;firstChanges=changes;inWin=true;ready()}}
   else if(latest>1&&sent[latest]&&!sent[latest].d){sent[latest].d=1;lat.push([latest,performance.now()-sent[latest].t]);lastAt=performance.now();if(latest==writes+1)done()}}});
 s.write({database:DB,addTarget:{query:{parent:DB+"/documents",structuredQuery:{from:[{collectionId:col}],...(limit?{limit:{value:limit}}:{}),orderBy:[{field:{fieldPath:"name"},direction:1}]}},targetId:2}});
 await rdy;const t0=performance.now();let lastResp;
 for(let v=2;v<=writes+1;v++){const due=t0+(v-2)*1000/hz;const w=due-performance.now();if(w>0)await new Promise(r=>setTimeout(r,w));sent[v]={t:performance.now()};
  await commit([{update:{name:`${DB}/documents/${col}/${id(0)}`,fields:{version:I(v),updatedAt:TS(Date.now())}},updateMask:{fieldPaths:["version","updatedAt"]},currentDocument:{exists:true}}]);lastResp=performance.now();if((v-1)%50==0)behind.push(v-latest)}
 await Promise.race([fin,new Promise(r=>setTimeout(r,60000))]);
 const L=lat.map(x=>x[1]);console.log(`${docs} docs${limit?" limit "+limit:""} @${hz}/s: initial ${firstChanges} docs ${(firstBytes/1024).toFixed(0)} KiB | ${writes} writes -> ${((changes-firstChanges)/writes).toFixed(1)} documents and ${((bytes-firstBytes)/writes/1024).toFixed(1)} KiB sent per write | seen ${lat.length}/${writes}, latency p50 ${pc(L,.5).toFixed(0)} p95 ${pc(L,.95).toFixed(0)} ms, last ${L.at(-1)?.toFixed(0)} ms | behind ${behind.join("/")} | drain ${((lastAt-lastResp)/1000).toFixed(1)} s`);
 s.end();c.close();process.exit(0)})().catch(e=>{console.log(e);process.exit(1)});
